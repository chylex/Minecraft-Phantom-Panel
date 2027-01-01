using MessagePack;

namespace Phantom.Common.Data.Web.AuditLog;

[MessagePackObject]
public sealed record AuditLogItem(
	[property: Key(0)] DateTime UtcTime,
	[property: Key(1)] Guid? UserGuid,
	[property: Key(2)] string? UserName,
	[property: Key(3)] AuditLogEventType EventType,
	[property: Key(4)] AuditLogSubjectType SubjectType,
	[property: Key(5)] string? SubjectId,
	[property: Key(6)] string? JsonData
);
