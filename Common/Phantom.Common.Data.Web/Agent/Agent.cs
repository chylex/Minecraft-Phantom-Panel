using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Data.Web.Agent;

[MessagePackObject]
public sealed record Agent(
	[property: Key(0)] Guid AgentGuid,
	[property: Key(1)] AgentConfiguration Configuration,
	[property: Key(2)] ImmutableArray<byte> ConnectionKey,
	[property: Key(3)] AgentRuntimeInfo RuntimeInfo,
	[property: Key(4)] AgentStats? Stats,
	[property: Key(5)] IAgentConnectionStatus ConnectionStatus
) {
	[IgnoreMember]
	public RamAllocationUnits? AvailableMemory => RuntimeInfo.MaxMemory - Stats?.RunningInstanceMemory;
}
