using MessagePack;

namespace Phantom.Common.Data.Web.Agent;

[MessagePackObject]
public sealed record AgentConfiguration(
	[property: Key(0)] string AgentName
) {
	public const int MaxAgentNameLength = 100;
}
