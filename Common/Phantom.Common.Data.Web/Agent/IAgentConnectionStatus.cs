using MessagePack;

namespace Phantom.Common.Data.Web.Agent;

[MessagePackObject]
[UnionTag<AgentIsOffline>(0)]
[UnionTag<AgentIsDisconnected>(1)]
[UnionTag<AgentIsOnline>(2)]
public interface IAgentConnectionStatus;

[MessagePackObject]
public sealed record AgentIsOffline : IAgentConnectionStatus;

[MessagePackObject]
public sealed record AgentIsDisconnected([property: Key(0)] DateTimeOffset LastPingTime) : IAgentConnectionStatus;

[MessagePackObject]
public sealed record AgentIsOnline : IAgentConnectionStatus;

public static class AgentConnectionStatus {
	public static readonly IAgentConnectionStatus Offline = new AgentIsOffline();
	public static readonly IAgentConnectionStatus Online = new AgentIsOnline();
	
	public static IAgentConnectionStatus Disconnected(DateTimeOffset lastPingTime) {
		return new AgentIsDisconnected(lastPingTime);
	}
}
