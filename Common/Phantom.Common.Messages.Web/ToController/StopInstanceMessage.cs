using System.Collections.Immutable;
using MessagePack;
using Phantom.Common.Data;
using Phantom.Common.Data.Replies;
using Phantom.Common.Data.Web.Users;
using Phantom.Utils.Actor;

namespace Phantom.Common.Messages.Web.ToController;

[MessagePackObject]
public sealed record StopInstanceMessage(
	[property: Key(0)] ImmutableArray<byte> AuthToken,
	[property: Key(1)] Guid AgentGuid,
	[property: Key(2)] Guid InstanceGuid,
	[property: Key(3)] ushort AfterSeconds
) : IMessageToController, ICanReply<Result<StopInstanceResult, UserInstanceActionFailure>>;
