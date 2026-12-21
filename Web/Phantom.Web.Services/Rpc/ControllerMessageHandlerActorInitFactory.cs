using Phantom.Web.Services.Agents;
using Phantom.Web.Services.Instances;
using Phantom.Web.Services.Users;

namespace Phantom.Web.Services.Rpc;

public sealed class ControllerMessageHandlerActorInitFactory(
	AgentManager agentManager,
	InstanceManager instanceManager,
	InstanceLogManager instanceLogManager,
	UserManager userManager
) {
	public ControllerMessageHandlerActor.Init Create() {
		return new ControllerMessageHandlerActor.Init(agentManager, instanceManager, instanceLogManager, userManager);
	}
}
