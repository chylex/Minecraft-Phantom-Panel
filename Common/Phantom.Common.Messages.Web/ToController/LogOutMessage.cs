using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Messages.Web.ToController;

[MessagePackObject]
public sealed record LogOutMessage(
	[property: Key(0)] Guid UserGuid,
	[property: Key(1)] ImmutableArray<byte> SessionToken
) : IMessageToController;
