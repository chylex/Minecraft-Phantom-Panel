using MessagePack;
using Phantom.Common.Data;
using Phantom.Common.Data.Agent.Instance.Stop;
using Phantom.Common.Data.Replies;
using Phantom.Utils.Actor;

namespace Phantom.Common.Messages.Agent.ToAgent;

[MessagePackObject]
public sealed record StopInstanceMessage(
	[property: Key(0)] Guid InstanceGuid,
	[property: Key(1)] InstanceStopRecipe StopRecipe
) : IMessageToAgent, ICanReply<Result<StopInstanceResult, InstanceActionFailure>>;
