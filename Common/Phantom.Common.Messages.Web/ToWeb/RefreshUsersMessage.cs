using System.Collections.Immutable;
using MessagePack;
using Phantom.Common.Data.Web.Users;

namespace Phantom.Common.Messages.Web.ToWeb;

[MessagePackObject]
public sealed record RefreshUsersMessage(
	[property: Key(0)] ImmutableArray<User> Users
) : IMessageToWeb;
