using System.Collections.Immutable;
using MemoryPack;

namespace Phantom.Common.Data.Web.Users;

[MemoryPackable(GenerateType.VersionTolerant)]
public readonly partial record struct NewUserPermissions(
	[property: MemoryPackOrder(0)] ImmutableHashSet<Guid> RoleGuids,
	[property: MemoryPackOrder(1)] bool AgentAccessSetIsInclusive,
	[property: MemoryPackOrder(2)] ImmutableHashSet<Guid> AgentGuids
);
