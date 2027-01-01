using MessagePack;
using Phantom.Common.Data;

namespace Phantom.Common.Messages.Agent.ToController;

[MessagePackObject]
public sealed record ReportAgentStatusMessage(
	[property: Key(0)] int RunningInstanceCount,
	[property: Key(1)] RamAllocationUnits RunningInstanceMemory
) : IMessageToController;
