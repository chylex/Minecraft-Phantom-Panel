using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;
using Phantom.Controller.Database.Entities;
using Phantom.Utils.Collections;

namespace Phantom.Controller.Database.Extensions;

public static class RoleEntityExtensions {
	extension(IQueryable<RoleEntity> query) {
		public async Task<ImmutableDictionary<Guid, RoleEntity>> ToDictionaryByGuid() {
			return await query.AsAsyncEnumerable()
			                  .ToImmutableDictionaryAsync(static r => r.RoleGuid, static r => r);
		}
	}
}
