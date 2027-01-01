using MessagePack;
using Phantom.Common.Data;
using Phantom.Common.Data.Agent.Instance;
using Phantom.Common.Data.Agent.Instance.Launch;
using Phantom.Common.Data.Agent.Instance.Stop;
using Phantom.Common.Data.Replies;
using Phantom.Utils.Actor;

namespace Phantom.Common.Messages.Agent.ToAgent;

[MessagePackObject]
public sealed record ConfigureInstanceMessage(
	[property: Key(0)] Guid InstanceGuid,
	[property: Key(1)] InstanceInfo Info,
	[property: Key(2)] InstanceLaunchRecipe? LaunchRecipe,
	[property: Key(3)] bool LaunchNow,
	[property: Key(4)] InstanceStopRecipe StopRecipe
) : IMessageToAgent, ICanReply<Result<ConfigureInstanceResult, InstanceActionFailure>>;
