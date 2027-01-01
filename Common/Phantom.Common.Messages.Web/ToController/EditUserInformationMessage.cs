using System.Collections.Immutable;
using MessagePack;
using Phantom.Common.Data;
using Phantom.Common.Data.Web.Users;
using Phantom.Utils.Actor;

namespace Phantom.Common.Messages.Web.ToController;

[MessagePackObject]
public sealed record EditUserInformationMessage(
	[property: Key(0)] ImmutableArray<byte> AuthToken,
	[property: Key(1)] Guid UserGuid,
	[property: Key(2)] NewUserInformation NewInformation
) : IMessageToController, ICanReply<Result<CreateOrEditUserResult, UserActionFailure>>;
