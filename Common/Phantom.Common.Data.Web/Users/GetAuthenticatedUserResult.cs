using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
public readonly record struct GetAuthenticatedUserResult([property: Key(0)] User? User);
