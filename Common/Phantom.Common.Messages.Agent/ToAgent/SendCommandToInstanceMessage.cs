using MessagePack;
using Phantom.Common.Data;
using Phantom.Common.Data.Replies;
using Phantom.Utils.Actor;

namespace Phantom.Common.Messages.Agent.ToAgent;

[MessagePackObject]
public sealed record SendCommandToInstanceMessage(
	[property: Key(0)] Guid InstanceGuid,
	[property: Key(1)] string Command
) : IMessageToAgent, ICanReply<Result<SendCommandToInstanceResult, InstanceActionFailure>>;
