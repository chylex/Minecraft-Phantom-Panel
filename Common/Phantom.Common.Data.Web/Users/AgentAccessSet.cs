using System.Collections.Immutable;
using MemoryPack;

namespace Phantom.Common.Data.Web.Users;

[MemoryPackable(GenerateType.VersionTolerant)]
public sealed partial record AgentAccessSet(
	[property: MemoryPackOrder(0)] bool IsInclusive,
	[property: MemoryPackOrder(1)] ImmutableHashSet<Guid> AgentGuids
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
