using Microsoft.EntityFrameworkCore;
using Phantom.Controller.Database.Entities;

namespace Phantom.Controller.Database.Helpers;

public sealed class AgentEntityUpsert : AbstractUpsertHelper<AgentEntity> {
	internal AgentEntityUpsert(ApplicationDbContext db) : base(db) {}
	
	private protected override DbSet<AgentEntity> Set => Db.Agents;
	
	private protected override AgentEntity Construct(Guid guid) {
		return new AgentEntity(guid);
	}
}
