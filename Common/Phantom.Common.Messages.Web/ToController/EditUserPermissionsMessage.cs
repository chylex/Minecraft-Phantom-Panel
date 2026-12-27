using System.Collections.Immutable;
using MemoryPack;
using Phantom.Common.Data;
using Phantom.Common.Data.Web.Users;
using Phantom.Utils.Actor;

namespace Phantom.Common.Messages.Web.ToController;

[MemoryPackable(GenerateType.VersionTolerant)]
public sealed partial record EditUserPermissionsMessage(
	[property: MemoryPackOrder(0)] ImmutableArray<byte> AuthToken,
	[property: MemoryPackOrder(1)] Guid SubjectUserGuid,
	[property: MemoryPackOrder(2)] NewUserPermissions NewPermissions
) : IMessageToController, ICanReply<Result<CreateOrEditUserResult, UserActionFailure>>;
