using MessagePack;

namespace Phantom.Common.Data.Instance;

[MessagePackObject]
public sealed record InstancePlayerCounts(
	[property: Key(0)] int Online,
	[property: Key(1)] int Maximum
);
