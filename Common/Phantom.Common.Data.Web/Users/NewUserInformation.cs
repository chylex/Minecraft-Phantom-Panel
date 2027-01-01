using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
public readonly record struct NewUserInformation(
	[property: Key(0)] string Name
);
