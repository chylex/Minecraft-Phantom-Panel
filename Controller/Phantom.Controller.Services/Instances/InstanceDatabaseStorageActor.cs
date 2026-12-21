using Phantom.Common.Data.Web.Instance;
using Phantom.Common.Data.Web.Java;
using Phantom.Controller.Database;
using Phantom.Controller.Database.Entities;
using Phantom.Controller.Database.Extensions;
using Phantom.Controller.Database.Helpers;
using Phantom.Utils.Actor;
using Phantom.Utils.Logging;
using Serilog;

namespace Phantom.Controller.Services.Instances;

sealed class InstanceDatabaseStorageActor : ReceiveActor<InstanceDatabaseStorageActor.ICommand> {
	private static readonly ILogger Logger = PhantomLogger.Create<InstanceDatabaseStorageActor>();
	
	public readonly record struct Init(Guid InstanceGuid, IDbContextProvider DbProvider, CancellationToken CancellationToken);
	
	public static Props<ICommand> Factory(Init init) {
		return Props<ICommand>.Create(() => new InstanceDatabaseStorageActor(init), new ActorConfiguration { SupervisorStrategy = SupervisorStrategies.Resume });
	}
	
	private readonly Guid instanceGuid;
	private readonly IDbContextProvider dbProvider;
	private readonly CancellationToken cancellationToken;
	
	private InstanceDatabaseStorageActor(Init init) {
		this.instanceGuid = init.InstanceGuid;
		this.dbProvider = init.DbProvider;
		this.cancellationToken = init.CancellationToken;
		
		ReceiveAsync<StoreInstanceConfigurationCommand>(StoreInstanceConfiguration);
		ReceiveAsync<StoreInstanceLaunchedCommand>(StoreInstanceLaunched);
		ReceiveAsync<StoreInstanceStoppedCommand>(StoreInstanceStopped);
		ReceiveAsync<StoreInstanceCommandSentCommand>(StoreInstanceCommandSent);
	}
	
	public interface ICommand;
	
	public sealed record StoreInstanceConfigurationCommand(Guid AuditLogUserGuid, bool IsCreatingInstance, InstanceConfiguration Configuration) : ICommand;
	
	public sealed record StoreInstanceLaunchedCommand(Guid AuditLogUserGuid) : ICommand;
	
	public sealed record StoreInstanceStoppedCommand(Guid AuditLogUserGuid) : ICommand;
	
	public sealed record StoreInstanceCommandSentCommand(Guid AuditLogUserGuid, string Command) : ICommand;
	
	private async Task StoreInstanceConfiguration(StoreInstanceConfigurationCommand command) {
		var configuration = command.Configuration;
		
		await using (var db = dbProvider.Get()) {
			InstanceEntity instanceEntity = db.InstanceUpsert.Fetch(instanceGuid);
			instanceEntity.AgentGuid = configuration.AgentGuid;
			instanceEntity.InstanceName = configuration.InstanceName;
			instanceEntity.ServerPort = configuration.ServerPort;
			instanceEntity.RconPort = configuration.RconPort;
			instanceEntity.MinecraftVersion = configuration.MinecraftVersion;
			instanceEntity.MinecraftServerKind = configuration.MinecraftServerKind;
			instanceEntity.MemoryAllocation = configuration.MemoryAllocation;
			instanceEntity.JavaRuntimeGuid = configuration.JavaRuntimeGuid;
			instanceEntity.JvmArguments = JvmArgumentsHelper.Join(configuration.JvmArguments);
			
			var auditLogWriter = new AuditLogWriter(db, command.AuditLogUserGuid);
			if (command.IsCreatingInstance) {
				auditLogWriter.InstanceCreated(instanceGuid);
			}
			else {
				auditLogWriter.InstanceEdited(instanceGuid);
			}
			
			await db.SaveChangesAsync(cancellationToken);
		}
		
		Logger.Information("Stored instance \"{InstanceName}\" (GUID {InstanceGuid}) in database.", configuration.InstanceName, instanceGuid);
	}
	
	private async Task StoreInstanceLaunched(StoreInstanceLaunchedCommand command) {
		await using var db = dbProvider.Get();
		
		var instanceEntity = await db.Instances.FindByGuid(instanceGuid, cancellationToken);
		instanceEntity?.LaunchAutomatically = true;
		
		var auditLogWriter = new AuditLogWriter(db, command.AuditLogUserGuid);
		auditLogWriter.InstanceLaunched(instanceGuid);
		
		await db.SaveChangesAsync(cancellationToken);
	}
	
	private async Task StoreInstanceStopped(StoreInstanceStoppedCommand command) {
		await using var db = dbProvider.Get();
		
		var instanceEntity = await db.Instances.FindByGuid(instanceGuid, cancellationToken);
		instanceEntity?.LaunchAutomatically = false;
		
		var auditLogWriter = new AuditLogWriter(db, command.AuditLogUserGuid);
		auditLogWriter.InstanceStopped(instanceGuid);
		
		await db.SaveChangesAsync(cancellationToken);
	}
	
	private async Task StoreInstanceCommandSent(StoreInstanceCommandSentCommand command) {
		await using var db = dbProvider.Get();
		
		var auditLogWriter = new AuditLogWriter(db, command.AuditLogUserGuid);
		auditLogWriter.InstanceCommandExecuted(instanceGuid, command.Command);
		
		await db.SaveChangesAsync(cancellationToken);
	}
}
