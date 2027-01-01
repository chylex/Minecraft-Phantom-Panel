using MessagePack;

namespace Phantom.Common.Data.Agent;

[MessagePackObject]
public sealed record AgentInfo(
	[property: Key(0)] ushort ProtocolVersion,
	[property: Key(1)] string BuildVersion,
	[property: Key(2)] ushort MaxInstances,
	[property: Key(3)] RamAllocationUnits MaxMemory,
	[property: Key(4)] AllowedPorts AllowedServerPorts,
	[property: Key(5)] AllowedPorts AllowedAdditionalPorts
);
