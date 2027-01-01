using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
public sealed record RoleInfo(
	[property: Key(0)] Guid Guid,
	[property: Key(1)] string Name
);
