using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Messages.Agent.ToController;

[MessagePackObject]
public sealed record InstanceOutputMessage(
	[property: Key(0)] Guid InstanceGuid,
	[property: Key(1)] ImmutableArray<string> Lines
) : IMessageToController;
