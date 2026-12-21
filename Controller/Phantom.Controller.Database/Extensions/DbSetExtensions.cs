using Microsoft.EntityFrameworkCore;

namespace Phantom.Controller.Database.Extensions;

public static class DbSetExtensions {
	extension<TEntity>(DbSet<TEntity> set) where TEntity : class {
		public ValueTask<TEntity?> FindByGuid(Guid guid, CancellationToken cancellationToken = default) {
			return set.FindAsync([guid], cancellationToken);
		}
	}
}
