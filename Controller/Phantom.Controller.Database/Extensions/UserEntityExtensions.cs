using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;
using Phantom.Controller.Database.Entities;

namespace Phantom.Controller.Database.Extensions;

public static class UserEntityExtensions {
	extension(IQueryable<UserEntity> query) {
		public IQueryable<UserEntity.View> SelectUserView() {
			return query.AsNoTracking()
			            .AsSplitQuery()
			            .Select(static user => new UserEntity.View(
				                    user.UserGuid,
				                    user.Name,
				                    user.PasswordHash,
				                    user.ExplicitPermissions.Select(static permission => permission.Id).ToImmutableHashSet(),
				                    user.Roles.SelectMany(static role => role.Permissions).Select(static permission => permission.Id).Distinct().ToImmutableHashSet(),
				                    user.Roles.Select(static role => role.RoleGuid).ToImmutableHashSet(),
				                    user.AgentAccessSetIsInclusive,
				                    user.Agents.Select(static agent => agent.AgentGuid).ToImmutableHashSet()
			                    ));
		}
		
		public async Task<UserEntity.View?> SelectUserViewByGuid(Guid userGuid) {
			return await query.Where(user => user.UserGuid == userGuid).SelectUserView().SingleOrDefaultAsync();
		}
		
		public async Task<UserEntity.View?> SelectUserViewByUsername(string username) {
			return await query.Where(user => user.Name == username).SelectUserView().SingleOrDefaultAsync();
		}
	}
}
