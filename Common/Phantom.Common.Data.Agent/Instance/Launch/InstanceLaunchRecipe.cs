using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Data.Agent.Instance.Launch;

[MessagePackObject]
public sealed record InstanceLaunchRecipe(
	[property: Key(0)] ImmutableArray<IInstanceLaunchStep> Preparation,
	[property: Key(1)] IInstancePath Executable,
	[property: Key(2)] ImmutableArray<IInstanceValue> Arguments
);
