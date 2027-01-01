using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
public sealed record AgentAccessSet(
	[property: Key(0)] bool IsInclusive,
	[property: Key(1)] ImmutableHashSet<Guid> AgentGuids
) {
	public static AgentAccessSet NoAgents => new (IsInclusive: true, AgentGuids: []);
	
	public bool AllowsAccessTo(Guid agentGuid) {
		if (IsInclusive) {
			return AgentGuids.Contains(agentGuid);
		}
		else {
			return !AgentGuids.Contains(agentGuid);
		}
	}
	
	public bool IsEquivalentTo(AgentAccessSet other) {
		return IsInclusive == other.IsInclusive && AgentGuids.SetEquals(other.AgentGuids);
	}
}
