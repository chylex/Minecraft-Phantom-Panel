using System.Collections.Immutable;
using MessagePack;
using Phantom.Common.Data.Web.Minecraft;

namespace Phantom.Common.Data.Web.Instance;

[MessagePackObject]
public sealed record InstanceConfiguration(
	[property: Key(0)] Guid AgentGuid,
	[property: Key(1)] string InstanceName,
	[property: Key(2)] ushort ServerPort,
	[property: Key(3)] ushort RconPort,
	[property: Key(4)] string MinecraftVersion,
	[property: Key(5)] MinecraftServerKind MinecraftServerKind,
	[property: Key(6)] RamAllocationUnits MemoryAllocation,
	[property: Key(7)] Guid JavaRuntimeGuid,
	[property: Key(8)] ImmutableArray<string> JvmArguments
) {
	public const int MaxInstanceNameLength = 100;
	public const int MaxJvmArgumentsLength = 15_000;
}
