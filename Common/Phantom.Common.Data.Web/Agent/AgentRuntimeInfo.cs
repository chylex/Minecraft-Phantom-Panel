using MessagePack;

namespace Phantom.Common.Data.Web.Agent;

[MessagePackObject]
public sealed record AgentRuntimeInfo(
	[property: Key(0)] AgentVersionInfo? VersionInfo = null,
	[property: Key(1)] ushort? MaxInstances = null,
	[property: Key(2)] RamAllocationUnits? MaxMemory = null,
	[property: Key(3)] AllowedPorts? AllowedServerPorts = null,
	[property: Key(4)] AllowedPorts? AllowedAdditionalPorts = null
);
