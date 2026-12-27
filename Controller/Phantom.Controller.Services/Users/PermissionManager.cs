using System.Collections.Immutable;
using Phantom.Common.Data.Web.Users;
using Phantom.Controller.Database;
using Phantom.Controller.Database.Entities;
using Phantom.Utils.Collections;
using Phantom.Utils.Logging;
using Phantom.Utils.Text;
using Serilog;

namespace Phantom.Controller.Services.Users;

sealed class PermissionManager(IDbContextProvider dbProvider) {
	private static readonly ILogger Logger = PhantomLogger.Create<PermissionManager>();
	
	public async Task Initialize() {
		await using var db = dbProvider.Get();
		
		var existingPermissions = await db.Permissions.AsAsyncEnumerable().ToImmutableDictionaryAsync(static p => p.Id, static p => p);
		
		var allPermissionIds = Permission.All.Select(static p => p.Id).ToImmutableHashSet();
		var existingPermissionIds = existingPermissions.Values.Select(static p => p.Id).ToImmutableHashSet();
		
		var permissionIdsToAdd = GetPermissionsToAdd(allPermissionIds, existingPermissionIds);
		var permissionIdsToRemove = GetPermissionsToRemove(allPermissionIds, existingPermissionIds);
		
		if (permissionIdsToAdd.IsEmpty && permissionIdsToRemove.IsEmpty) {
			return;
		}
		
		if (!permissionIdsToAdd.IsEmpty) {
			Logger.Information("Adding default permissions: {Permissions}", string.Join(", ", permissionIdsToAdd));
			
			foreach (var permissionId in permissionIdsToAdd) {
				db.Permissions.Add(new PermissionEntity(permissionId));
			}
		}
		
		if (!permissionIdsToRemove.IsEmpty) {
			Logger.Information("Removing default permissions: {Permissions}", string.Join(", ", permissionIdsToRemove));
			
			foreach (var permissionId in permissionIdsToRemove) {
				db.Permissions.Remove(existingPermissions[permissionId]);
			}
		}
		
		await db.SaveChangesAsync();
	}
	
	public static ImmutableArray<string> GetPermissionsToAdd(ImmutableHashSet<string> allPermissionIds, ImmutableHashSet<string> existingPermissionIds) {
		return allPermissionIds.Except(existingPermissionIds).Order(StringComparers.Natural).ToImmutableArray();
	}
	
	public static ImmutableArray<string> GetPermissionsToRemove(ImmutableHashSet<string> allPermissionIds, ImmutableHashSet<string> existingPermissionIds) {
		return existingPermissionIds.Except(allPermissionIds).Order(StringComparers.Natural).ToImmutableArray();
	}
}
