using Microsoft.EntityFrameworkCore;
using Phantom.Controller.Database.Entities;

namespace Phantom.Controller.Database.Helpers;

public sealed class InstanceEntityUpsert : AbstractUpsertHelper<InstanceEntity> {
	internal InstanceEntityUpsert(ApplicationDbContext db) : base(db) {}
	
	private protected override DbSet<InstanceEntity> Set => Db.Instances;
	
	private protected override InstanceEntity Construct(Guid guid) {
		return new InstanceEntity(guid);
	}
}
