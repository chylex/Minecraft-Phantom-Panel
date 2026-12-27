using Akka.Actor;
using Phantom.Common.Data.Web.Agent;
using Phantom.Controller.Database;
using Phantom.Controller.Database.Entities;
using Phantom.Controller.Database.Extensions;
using Phantom.Controller.Database.Helpers;
using Phantom.Controller.Services.Users;
using Phantom.Utils.Actor;
using Phantom.Utils.Logging;
using Phantom.Utils.Rpc;
using Serilog;

namespace Phantom.Controller.Services.Agents;

sealed class AgentDatabaseStorageActor : ReceiveActor<AgentDatabaseStorageActor.ICommand>, IWithTimers {
	private static readonly ILogger Logger = PhantomLogger.Create<AgentDatabaseStorageActor>();
	
	public readonly record struct Init(Guid AgentGuid, UserManager UserManager, IDbContextProvider DbProvider, CancellationToken CancellationToken);
	
	public static Props<ICommand> Factory(Init init) {
		return Props<ICommand>.Create(() => new AgentDatabaseStorageActor(init), new ActorConfiguration { SupervisorStrategy = SupervisorStrategies.Resume });
	}
	
	public ITimerScheduler Timers { get; set; } = null!;
	
	private readonly Guid agentGuid;
	private readonly UserManager userManager;
	private readonly IDbContextProvider dbProvider;
	private readonly CancellationToken cancellationToken;
	
	private StoreAgentRuntimeInfoCommand? storeRuntimeInfoCommand;
	
	private AgentDatabaseStorageActor(Init init) {
		this.agentGuid = init.AgentGuid;
		this.userManager = init.UserManager;
		this.dbProvider = init.DbProvider;
		this.cancellationToken = init.CancellationToken;
		
		Receive<StoreAgentRuntimeInfoCommand>(StoreAgentRuntimeInfo);
		ReceiveAsync<StoreAgentConfigurationCommand>(StoreAgentConfiguration);
		ReceiveAsync<FlushAgentRuntimeInfoCommand>(FlushAgentRuntimeInfo);
	}
	
	public interface ICommand;
	
	public sealed record StoreAgentConfigurationCommand(Guid LoggedInUserGuid, AgentConfiguration Configuration) : ICommand;
	
	public sealed record StoreAgentRuntimeInfoCommand(AgentRuntimeInfo RuntimeInfo) : ICommand;
	
	private sealed record FlushAgentRuntimeInfoCommand : ICommand;
	
	private async Task StoreAgentConfiguration(StoreAgentConfigurationCommand command) {
		await FlushAgentRuntimeInfo();
		
		bool wasCreated;
		
		await using (var db = dbProvider.Get()) {
			UserEntity? updatedUserEntity = null;
			
			var agentEntity = db.AgentUpsert.Fetch(agentGuid, out wasCreated);
			
			agentEntity.Name = command.Configuration.AgentName;
			
			if (wasCreated) {
				agentEntity.AuthSecret = AuthSecret.Generate();
				
				updatedUserEntity = await db.Users.FindByGuid(command.LoggedInUserGuid, cancellationToken);
				if (updatedUserEntity is { AgentAccessSetIsInclusive: true }) {
					updatedUserEntity.Agents.Add(agentEntity);
				}
			}
			
			var auditLogWriter = new AuditLogWriter(db, command.LoggedInUserGuid);
			if (wasCreated) {
				auditLogWriter.AgentCreated(agentGuid);
			}
			else {
				auditLogWriter.AgentEdited(agentGuid);
			}
			
			await db.SaveChangesAsync(cancellationToken);
			
			if (updatedUserEntity != null) {
				await userManager.NotifyControllerStateAfterCreateOrUpdate(db, updatedUserEntity, wasCreated: false);
			}
		}
		
		// ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
		if (wasCreated) {
			Logger.Information("Created agent \"{AgentName}\" (GUID {AgentGuid}) in database.", command.Configuration.AgentName, agentGuid);
		}
		else {
			Logger.Information("Edited agent \"{AgentName}\" (GUID {AgentGuid}) in database.", command.Configuration.AgentName, agentGuid);
		}
	}
	
	private void StoreAgentRuntimeInfo(StoreAgentRuntimeInfoCommand command) {
		storeRuntimeInfoCommand = command;
		ScheduleFlush(TimeSpan.FromSeconds(2));
	}
	
	private void ScheduleFlush(TimeSpan delay) {
		if (storeRuntimeInfoCommand != null) {
			Timers.StartSingleTimer("FlushChanges", new FlushAgentRuntimeInfoCommand(), delay, Self);
		}
	}
	
	private Task FlushAgentRuntimeInfo(FlushAgentRuntimeInfoCommand command) {
		return FlushAgentRuntimeInfo();
	}
	
	private async Task FlushAgentRuntimeInfo() {
		if (storeRuntimeInfoCommand == null) {
			return;
		}
		
		string agentName;
		
		await using (var db = dbProvider.Get()) {
			var agentEntity = await db.Agents.FindByGuid(agentGuid, cancellationToken);
			if (agentEntity == null) {
				return;
			}
			
			agentName = agentEntity.Name;
			
			try {
				agentEntity.ProtocolVersion = storeRuntimeInfoCommand.RuntimeInfo.VersionInfo?.ProtocolVersion;
				agentEntity.BuildVersion = storeRuntimeInfoCommand.RuntimeInfo.VersionInfo?.BuildVersion;
				agentEntity.MaxInstances = storeRuntimeInfoCommand.RuntimeInfo.MaxInstances;
				agentEntity.MaxMemory = storeRuntimeInfoCommand.RuntimeInfo.MaxMemory;
				
				await db.SaveChangesAsync(cancellationToken);
			} catch (Exception e) {
				ScheduleFlush(TimeSpan.FromSeconds(10));
				Logger.Error(e, "Could not update agent \"{AgentName}\" (GUID {AgentGuid}) in database.", agentEntity.Name, agentGuid);
				return;
			}
		}
		
		Logger.Information("Updated agent \"{AgentName}\" (GUID {AgentGuid}) in database.", agentName, agentGuid);
		
		storeRuntimeInfoCommand = null;
	}
}
