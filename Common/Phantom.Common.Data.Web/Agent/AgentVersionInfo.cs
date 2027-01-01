using MessagePack;

namespace Phantom.Common.Data.Web.Agent;

[MessagePackObject]
public readonly record struct AgentVersionInfo(
	[property: Key(0)] ushort ProtocolVersion,
	[property: Key(1)] string BuildVersion
);
