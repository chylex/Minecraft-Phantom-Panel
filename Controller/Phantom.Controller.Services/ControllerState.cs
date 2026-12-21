using System.Collections.Immutable;
using Phantom.Common.Data.Java;
using Phantom.Common.Data.Web.Agent;
using Phantom.Common.Data.Web.Instance;
using Phantom.Common.Data.Web.Users;
using Phantom.Utils.Actor.Event;

namespace Phantom.Controller.Services;

using AgentDictionary = ImmutableDictionary<Guid, Agent>;
using AgentJavaRuntimesDictionary = ImmutableDictionary<Guid, ImmutableArray<TaggedJavaRuntime>>;
using InstanceDictionary = ImmutableDictionary<Guid, Instance>;
using UserDictionary = ImmutableDictionary<Guid, User>;

sealed class ControllerState {
	private readonly ObservableState<AgentDictionary> agentsByGuid = new (AgentDictionary.Empty);
	private readonly ObservableState<AgentJavaRuntimesDictionary> agentJavaRuntimesByGuid = new (AgentJavaRuntimesDictionary.Empty);
	private readonly ObservableState<InstanceDictionary> instancesByGuid = new (InstanceDictionary.Empty);
	private readonly ObservableState<UserDictionary> usersByGuid = new (UserDictionary.Empty);
	
	public AgentDictionary AgentsByGuid => agentsByGuid.State;
	public AgentJavaRuntimesDictionary AgentJavaRuntimesByGuid => agentJavaRuntimesByGuid.State;
	public InstanceDictionary InstancesByGuid => instancesByGuid.State;
	public UserDictionary UsersByGuid => usersByGuid.State;
	
	public ObservableState<AgentDictionary>.Receiver AgentsByGuidReceiver => agentsByGuid.ReceiverSide;
	public ObservableState<AgentJavaRuntimesDictionary>.Receiver AgentJavaRuntimesByGuidReceiver => agentJavaRuntimesByGuid.ReceiverSide;
	public ObservableState<InstanceDictionary>.Receiver InstancesByGuidReceiver => instancesByGuid.ReceiverSide;
	public ObservableState<UserDictionary>.Receiver UsersByGuidReceiver => usersByGuid.ReceiverSide;
	
	public void UpdateAgent(Agent agent) {
		agentsByGuid.PublisherSide.Publish(static (agentsByGuid, agent) => agentsByGuid.SetItem(agent.AgentGuid, agent), agent);
	}
	
	public void UpdateAgentJavaRuntimes(Guid agentGuid, ImmutableArray<TaggedJavaRuntime> runtimes) {
		agentJavaRuntimesByGuid.PublisherSide.Publish(static (agentJavaRuntimesByGuid, agentGuid, runtimes) => agentJavaRuntimesByGuid.SetItem(agentGuid, runtimes), agentGuid, runtimes);
	}
	
	public void UpdateInstance(Instance instance) {
		instancesByGuid.PublisherSide.Publish(static (instancesByGuid, instance) => instancesByGuid.SetItem(instance.InstanceGuid, instance), instance);
	}
	
	public void UpdateUser(User user) {
		usersByGuid.PublisherSide.Publish(static (usersByGuid, user) => usersByGuid.SetItem(user.UserGuid, user), user);
	}
	
	public void ForgetUser(Guid userGuid) {
		usersByGuid.PublisherSide.Publish(static (usersByGuid, userGuid) => usersByGuid.Remove(userGuid), userGuid);
	}
}
