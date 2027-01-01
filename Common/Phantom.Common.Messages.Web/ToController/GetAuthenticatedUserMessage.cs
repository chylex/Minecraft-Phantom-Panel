using System.Collections.Immutable;
using MessagePack;
using Phantom.Common.Data.Web.Users;
using Phantom.Utils.Actor;

namespace Phantom.Common.Messages.Web.ToController;

[MessagePackObject]
public sealed record GetAuthenticatedUserMessage(
	[property: Key(0)] Guid UserGuid,
	[property: Key(1)] ImmutableArray<byte> AuthToken
) : IMessageToController, ICanReply<GetAuthenticatedUserResult>;
