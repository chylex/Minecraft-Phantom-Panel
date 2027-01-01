using MessagePack;
using Phantom.Common.Data.Instance;

namespace Phantom.Common.Messages.Agent.ToController;

[MessagePackObject]
public sealed record ReportInstancePlayerCountsMessage(
	[property: Key(0)] Guid InstanceGuid,
	[property: Key(1)] InstancePlayerCounts? PlayerCounts
) : IMessageToController;
