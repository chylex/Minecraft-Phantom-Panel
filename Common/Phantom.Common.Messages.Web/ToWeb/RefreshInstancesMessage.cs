using System.Collections.Immutable;
using MessagePack;
using Phantom.Common.Data.Web.Instance;

namespace Phantom.Common.Messages.Web.ToWeb;

[MessagePackObject]
public sealed record RefreshInstancesMessage(
	[property: Key(0)] ImmutableArray<Instance> Instances
) : IMessageToWeb;
