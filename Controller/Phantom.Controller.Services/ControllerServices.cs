using Akka.Actor;
using Phantom.Controller.Database;
using Phantom.Controller.Minecraft;
using Phantom.Controller.Services.Agents;
using Phantom.Controller.Services.Events;
using Phantom.Controller.Services.Instances;
using Phantom.Controller.Services.Rpc;
using Phantom.Controller.Services.Users;
using Phantom.Utils.Actor;
using Phantom.Utils.Rpc.Runtime.Server;
using Phantom.Utils.Rpc.Runtime.Tls;
using IRpcAgentRegistrar = Phantom.Utils.Rpc.Runtime.Server.IRpcServerClientRegistrar<Phantom.Common.Messages.Agent.IMessageToController, Phantom.Common.Messages.Agent.IMessageToAgent>;
using IRpcWebRegistrar = Phantom.Utils.Rpc.Runtime.Server.IRpcServerClientRegistrar<Phantom.Common.Messages.Web.IMessageToController, Phantom.Common.Messages.Web.IMessageToWeb>;

namespace Phantom.Controller.Services;

public sealed class ControllerServices : IDisposable {
	public ActorSystem ActorSystem { get; }
	
	private ControllerState ControllerState { get; }
	private MinecraftVersions MinecraftVersions { get; }
	private MinecraftInstanceRecipes MinecraftInstanceRecipes { get; }
	
	private UserManager UserManager { get; }
	private RoleManager RoleManager { get; }
	private UserLoginManager UserLoginManager { get; }
	private PermissionManager PermissionManager { get; }
	private AuditLogManager AuditLogManager { get; }
	
	private AgentManager AgentManager { get; }
	private InstanceLogManager InstanceLogManager { get; }
	private EventLogManager EventLogManager { get; }
	
	public IRpcServerClientAuthProvider AgentAuthProvider { get; }
	public IRpcServerClientHandshake AgentHandshake { get; }
	public IRpcAgentRegistrar AgentRegistrar { get; }
	public IRpcWebRegistrar WebRegistrar { get; }
	
	private readonly IDbContextProvider dbProvider;
	private readonly CancellationToken cancellationToken;
	
	public ControllerServices(IDbContextProvider dbProvider, RpcCertificateThumbprint agentCertificateThumbprint, CancellationToken shutdownCancellationToken) {
		this.dbProvider = dbProvider;
		this.cancellationToken = shutdownCancellationToken;
		
		this.ActorSystem = ActorSystemFactory.Create("Controller");
		
		this.ControllerState = new ControllerState();
		this.MinecraftVersions = new MinecraftVersions();
		this.MinecraftInstanceRecipes = new MinecraftInstanceRecipes(MinecraftVersions);
		
		this.UserManager = new UserManager(ControllerState, dbProvider, cancellationToken);
		this.RoleManager = new RoleManager(dbProvider);
		this.UserLoginManager = new UserLoginManager(dbProvider, ControllerState);
		this.PermissionManager = new PermissionManager(dbProvider);
		this.AuditLogManager = new AuditLogManager(dbProvider);
		
		this.AgentManager = new AgentManager(ActorSystem, new AgentConnectionKeys(agentCertificateThumbprint), ControllerState, MinecraftInstanceRecipes, UserManager, dbProvider, cancellationToken);
		this.InstanceLogManager = new InstanceLogManager();
		this.EventLogManager = new EventLogManager(ControllerState, ActorSystem, dbProvider, shutdownCancellationToken);
		
		this.AgentAuthProvider = new AgentClientAuthProvider(AgentManager);
		this.AgentHandshake = new AgentClientHandshake(AgentManager);
		this.AgentRegistrar = new AgentClientRegistrar(ActorSystem, AgentManager, InstanceLogManager, EventLogManager);
		this.WebRegistrar = new WebClientRegistrar(ActorSystem, ControllerState, InstanceLogManager, UserManager, RoleManager, UserLoginManager, AuditLogManager, AgentManager, MinecraftVersions, EventLogManager);
	}
	
	public async Task Initialize() {
		await DatabaseMigrator.Run(dbProvider, cancellationToken);
		await PermissionManager.Initialize();
		await RoleManager.Initialize();
		await UserManager.Initialize();
		await AgentManager.Initialize();
	}
	
	public void Dispose() {
		ActorSystem.Dispose();
	}
}
