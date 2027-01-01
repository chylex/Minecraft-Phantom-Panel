using MessagePack;
using Phantom.Common.Data.Web.Users;
using Phantom.Utils.Actor;

namespace Phantom.Common.Messages.Web.ToController;

[MessagePackObject]
public sealed record CreateOrUpdateAdministratorUserMessage(
	[property: Key(0)] string Username,
	[property: Key(1)] string Password
) : IMessageToController, ICanReply<CreateOrUpdateAdministratorUserResult>;
