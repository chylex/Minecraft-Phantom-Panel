using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Data.Agent.Instance.Stop;

[MessagePackObject]
public sealed record InstanceStopRecipe(
	[property: Key(0)] ImmutableArray<IInstanceStopStep> Preparation,
	[property: Key(1)] IInstanceValue StopCommand
);
