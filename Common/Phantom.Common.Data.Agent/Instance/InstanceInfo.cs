using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Data.Agent.Instance;

[MessagePackObject]
public sealed record InstanceInfo(
	[property: Key(0)] string InstanceName,
	[property: Key(1)] ushort ServerPort,
	[property: Key(2)] ImmutableSortedSet<ushort> AdditionalPorts,
	[property: Key(3)] RamAllocationUnits MemoryAllocation
);
