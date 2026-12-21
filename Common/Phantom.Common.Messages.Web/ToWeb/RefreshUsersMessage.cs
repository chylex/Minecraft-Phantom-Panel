using System.Collections.Immutable;
using MemoryPack;
using Phantom.Common.Data.Web.Users;

namespace Phantom.Common.Messages.Web.ToWeb;

[MemoryPackable(GenerateType.VersionTolerant)]
public sealed partial record RefreshUsersMessage(
	[property: MemoryPackOrder(0)] ImmutableArray<User> Users
) : IMessageToWeb;
