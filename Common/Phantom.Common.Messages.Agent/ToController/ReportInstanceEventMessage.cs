using MessagePack;
using Phantom.Common.Data.Instance;

namespace Phantom.Common.Messages.Agent.ToController;

[MessagePackObject]
public sealed record ReportInstanceEventMessage(
	[property: Key(0)] Guid EventGuid,
	[property: Key(1)] DateTime UtcTime,
	[property: Key(2)] Guid InstanceGuid,
	[property: Key(3)] IInstanceEvent Event
) : IMessageToController;
