using MessagePack;
using Phantom.Common.Data.Web.Users;
using Phantom.Utils.Actor;

namespace Phantom.Common.Messages.Web.ToController;

[MessagePackObject]
public sealed record LogInMessage(
	[property: Key(0)] string Username,
	[property: Key(1)] string Password
) : IMessageToController, ICanReply<LogInResult>;
