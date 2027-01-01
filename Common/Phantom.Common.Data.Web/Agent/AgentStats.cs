using MessagePack;

namespace Phantom.Common.Data.Web.Agent;

[MessagePackObject]
public sealed record AgentStats(
	[property: Key(0)] int RunningInstanceCount,
	[property: Key(1)] RamAllocationUnits RunningInstanceMemory
);
