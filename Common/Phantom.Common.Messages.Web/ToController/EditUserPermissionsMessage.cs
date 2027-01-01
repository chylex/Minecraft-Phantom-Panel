using System.Collections.Immutable;
using MessagePack;
using Phantom.Common.Data;
using Phantom.Common.Data.Web.Users;
using Phantom.Utils.Actor;

namespace Phantom.Common.Messages.Web.ToController;

[MessagePackObject]
public sealed record EditUserPermissionsMessage(
	[property: Key(0)] ImmutableArray<byte> AuthToken,
	[property: Key(1)] Guid SubjectUserGuid,
	[property: Key(2)] NewUserPermissions NewPermissions
) : IMessageToController, ICanReply<Result<CreateOrEditUserResult, UserActionFailure>>;
