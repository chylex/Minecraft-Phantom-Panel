using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;
using Phantom.Common.Data.Web.Users;
using Phantom.Controller.Database;
using Phantom.Controller.Database.Entities;
using Phantom.Utils.Collections;
using Phantom.Utils.Logging;
using Serilog;

namespace Phantom.Controller.Services.Users;

sealed class RoleManager(IDbContextProvider dbProvider) {
	private static readonly ILogger Logger = PhantomLogger.Create<RoleManager>();
	
	internal async Task Initialize() {
		Logger.Information("Adding default roles to database.");
		
		await using var db = dbProvider.Get();
		
		var permissions = await db.Permissions
		                          .AsAsyncEnumerable()
		                          .ToImmutableDictionaryAsync(static p => p.Id, static p => p);
		
		var existingRoleEntities = await db.Roles
		                                   .Include(static r => r.Permissions)
		                                   .AsAsyncEnumerable()
		                                   .ToImmutableDictionaryAsync(static r => r.RoleGuid, static r => r);
		
		foreach (var role in Role.All) {
			if (!existingRoleEntities.TryGetValue(role.Guid, out var roleEntity)) {
				Logger.Information("Adding default role \"{Name}\".", role.Name);
				db.Roles.Add(roleEntity = new RoleEntity(role.Guid, role.Name));
			}
			
			var rolePermissionIds = role.Permissions.Select(static p => p.Id).ToImmutableHashSet();
			var existingPermissionIds = roleEntity.Permissions.Select(static p => p.Id).ToImmutableHashSet();
			
			var missingPermissionIds = PermissionManager.GetPermissionsToAdd(rolePermissionIds, existingPermissionIds);
			if (!missingPermissionIds.IsEmpty) {
				Logger.Information("Assigning default permission to role \"{Name}\": {Permissions}", role.Name, string.Join(", ", missingPermissionIds));
				foreach (var permissionId in missingPermissionIds) {
					roleEntity.Permissions.Add(permissions[permissionId]);
				}
			}
		}
		
		await db.SaveChangesAsync();
	}
	
	public async Task<ImmutableArray<RoleInfo>> GetAll() {
		await using var db = dbProvider.Get();
		
		return await db.Roles
		               .Select(static r => new RoleInfo(r.RoleGuid, r.Name))
		               .AsAsyncEnumerable()
		               .ToImmutableArrayAsync();
	}
}
