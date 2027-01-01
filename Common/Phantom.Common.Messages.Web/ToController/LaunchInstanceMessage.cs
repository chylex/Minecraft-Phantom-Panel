using System.Collections.Immutable;
using MessagePack;
using Phantom.Common.Data;
using Phantom.Common.Data.Replies;
using Phantom.Common.Data.Web.Users;
using Phantom.Utils.Actor;

namespace Phantom.Common.Messages.Web.ToController;

[MessagePackObject]
public sealed record LaunchInstanceMessage(
	[property: Key(0)] ImmutableArray<byte> AuthToken,
	[property: Key(1)] Guid AgentGuid,
	[property: Key(2)] Guid InstanceGuid
) : IMessageToController, ICanReply<Result<LaunchInstanceResult, UserInstanceActionFailure>>;
