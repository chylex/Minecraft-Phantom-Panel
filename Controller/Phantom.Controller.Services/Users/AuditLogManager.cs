using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;
using Phantom.Common.Data;
using Phantom.Common.Data.Web.AuditLog;
using Phantom.Common.Data.Web.Users;
using Phantom.Controller.Database;
using Phantom.Utils.Collections;

namespace Phantom.Controller.Services.Users;

sealed class AuditLogManager(IDbContextProvider dbProvider) {
	public async Task<Result<ImmutableArray<AuditLogItem>, UserActionFailure>> GetMostRecentItems(LoggedInUser loggedInUser, int count) {
		if (!loggedInUser.CheckPermission(Permission.ViewAudit)) {
			return UserActionFailure.NotAuthorized;
		}
		
		await using var db = dbProvider.Get();
		
		return await db.AuditLog
		               .Include(static al => al.User)
		               .AsQueryable()
		               .OrderByDescending(static al => al.UtcTime)
		               .Take(count)
		               .AsAsyncEnumerable()
		               .Select(static al => new AuditLogItem(al.UtcTime, al.UserGuid, al.User?.Name, al.EventType, al.SubjectType, al.SubjectId, al.Data?.RootElement.ToString()))
		               .ToImmutableArrayAsync(CancellationToken.None);
	}
}
