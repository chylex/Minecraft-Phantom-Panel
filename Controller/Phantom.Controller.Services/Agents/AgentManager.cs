using System.Collections.Concurrent;
using System.Collections.Immutable;
using Akka.Actor;
using Phantom.Common.Data;
using Phantom.Common.Data.Replies;
using Phantom.Common.Data.Web.Agent;
using Phantom.Common.Data.Web.Users;
using Phantom.Common.Messages.Agent.Handshake;
using Phantom.Common.Messages.Agent.ToAgent;
using Phantom.Controller.Database;
using Phantom.Controller.Minecraft;
using Phantom.Controller.Services.Users;
using Phantom.Utils.Actor;
using Phantom.Utils.Logging;
using Phantom.Utils.Rpc;
using Serilog;

namespace Phantom.Controller.Services.Agents;

sealed class AgentManager(
	IActorRefFactory actorSystem,
	AgentConnectionKeys agentConnectionKeys,
	ControllerState controllerState,
	MinecraftInstanceRecipes minecraftInstanceRecipes,
	UserManager userManager,
	IDbContextProvider dbProvider,
	CancellationToken cancellationToken
) {
	private static readonly ILogger Logger = PhantomLogger.Create<AgentManager>();
	
	private readonly ConcurrentDictionary<Guid, ActorRef<AgentActor.ICommand>> agentsByAgentGuid = new ();
	
	public async Task Initialize() {
		await using var db = dbProvider.Get();
		
		await foreach (var agentEntity in db.Agents.AsAsyncEnumerable().WithCancellation(cancellationToken)) {
			var agentGuid = agentEntity.AgentGuid;
			
			if (AddAgent(loggedInUserGuid: null, agentGuid, agentEntity.Configuration, agentEntity.AuthSecret, agentEntity.RuntimeInfo)) {
				Logger.Information("Loaded agent \"{AgentName}\" (GUID {AgentGuid}) from database.", agentEntity.Name, agentGuid);
			}
		}
	}
	
	private bool AddAgent(Guid? loggedInUserGuid, Guid agentGuid, AgentConfiguration configuration, AuthSecret authSecret, AgentRuntimeInfo runtimeInfo) {
		var init = new AgentActor.Init(loggedInUserGuid, agentGuid, configuration, authSecret, runtimeInfo, agentConnectionKeys, controllerState, minecraftInstanceRecipes, userManager, dbProvider, cancellationToken);
		var name = "Agent:" + agentGuid;
		return agentsByAgentGuid.TryAdd(agentGuid, actorSystem.ActorOf(AgentActor.Factory(init), name));
	}
	
	public async Task<ImmutableArray<ConfigureInstanceMessage>?> RegisterAgent(Guid agentGuid, AgentRegistration registration) {
		if (!agentsByAgentGuid.TryGetValue(agentGuid, out var agentActor)) {
			return null;
		}
		
		var agentInfo = registration.AgentInfo;
		var agentVersionInfo = new AgentVersionInfo(agentInfo.ProtocolVersion, agentInfo.BuildVersion);
		var agentRuntimeInfo = new AgentRuntimeInfo(agentVersionInfo, agentInfo.MaxInstances, agentInfo.MaxMemory, agentInfo.AllowedServerPorts, agentInfo.AllowedAdditionalPorts);
		
		return await agentActor.Request(new AgentActor.RegisterCommand(agentRuntimeInfo, registration.JavaRuntimes), cancellationToken);
	}
	
	public async Task<AuthSecret?> GetAgentAuthSecret(Guid agentGuid) {
		if (agentsByAgentGuid.TryGetValue(agentGuid, out var agent)) {
			return await agent.Request(new AgentActor.GetAuthSecretCommand(), cancellationToken);
		}
		else {
			return null;
		}
	}
	
	public bool TellAgent(Guid agentGuid, AgentActor.ICommand command) {
		if (agentsByAgentGuid.TryGetValue(agentGuid, out var agent)) {
			agent.Tell(command);
			return true;
		}
		else {
			Logger.Warning("Could not deliver command {CommandType} to unknown agent {AgentGuid}.", command.GetType().Name, agentGuid);
			return false;
		}
	}
	
	public Result<CreateOrUpdateAgentResult, UserActionFailure> CreateOrUpdateAgent(LoggedInUser loggedInUser, Guid agentGuid, AgentConfiguration configuration) {
		if (!loggedInUser.CheckPermission(Permission.EditAgents)) {
			return UserActionFailure.NotAuthorized;
		}
		
		if (configuration.AgentName.Length == 0) {
			return CreateOrUpdateAgentResult.AgentNameMustNotBeEmpty;
		}
		
		if (!agentsByAgentGuid.TryGetValue(agentGuid, out var agent)) {
			AddAgent(loggedInUser.Guid!.Value, agentGuid, configuration, AuthSecret.Generate(), new AgentRuntimeInfo());
			return CreateOrUpdateAgentResult.Success;
		}
		else if (!loggedInUser.HasAccessToAgent(agentGuid)) {
			return UserActionFailure.NotAuthorized;
		}
		else {
			agent.Tell(new AgentActor.ConfigureAgentCommand(loggedInUser.Guid!.Value, configuration));
			return CreateOrUpdateAgentResult.Success;
		}
	}
	
	public async Task<Result<TReply, UserInstanceActionFailure>> DoInstanceAction<TCommand, TReply>(LoggedInUser loggedInUser, Permission requiredPermission, Guid agentGuid, Func<Guid, TCommand> commandFactoryFromLoggedInUserGuid) where TCommand : class, AgentActor.ICommand, ICanReply<Result<TReply, InstanceActionFailure>> {
		if (!loggedInUser.HasAccessToAgent(agentGuid) || !loggedInUser.CheckPermission(requiredPermission)) {
			return (UserInstanceActionFailure) UserActionFailure.NotAuthorized;
		}
		
		if (!agentsByAgentGuid.TryGetValue(agentGuid, out var agent)) {
			return (UserInstanceActionFailure) InstanceActionFailure.AgentDoesNotExist;
		}
		
		var command = commandFactoryFromLoggedInUserGuid(loggedInUser.Guid!.Value);
		var result = await agent.Request(command, cancellationToken);
		return result.MapError(static error => (UserInstanceActionFailure) error);
	}
}
