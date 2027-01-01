using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
public readonly record struct NewUserPermissions(
	[property: Key(0)] ImmutableHashSet<Guid> RoleGuids,
	[property: Key(1)] bool AgentAccessSetIsInclusive,
	[property: Key(2)] ImmutableHashSet<Guid> AgentGuids
);
