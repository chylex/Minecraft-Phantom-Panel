using MessagePack;

namespace Phantom.Common.Data.Web.EventLog;

[MessagePackObject]
public sealed record EventLogItem(
	[property: Key(0)] DateTime UtcTime,
	[property: Key(1)] Guid? AgentGuid,
	[property: Key(2)] EventLogEventType EventType,
	[property: Key(3)] EventLogSubjectType SubjectType,
	[property: Key(4)] string SubjectId,
	[property: Key(5)] string? JsonData
);
