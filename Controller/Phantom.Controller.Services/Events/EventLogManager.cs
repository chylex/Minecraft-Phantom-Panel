using System.Collections.Immutable;
using Akka.Actor;
using Microsoft.EntityFrameworkCore;
using Phantom.Common.Data;
using Phantom.Common.Data.Web.EventLog;
using Phantom.Common.Data.Web.Users;
using Phantom.Controller.Database;
using Phantom.Controller.Services.Users;
using Phantom.Utils.Actor;
using Phantom.Utils.Collections;

namespace Phantom.Controller.Services.Events;

sealed partial class EventLogManager {
	private readonly ControllerState controllerState;
	private readonly ActorRef<EventLogDatabaseStorageActor.ICommand> databaseStorageActor;
	private readonly IDbContextProvider dbProvider;
	private readonly CancellationToken cancellationToken;
	
	public EventLogManager(ControllerState controllerState, IActorRefFactory actorSystem, IDbContextProvider dbProvider, CancellationToken cancellationToken) {
		this.controllerState = controllerState;
		this.databaseStorageActor = actorSystem.ActorOf(EventLogDatabaseStorageActor.Factory(new EventLogDatabaseStorageActor.Init(dbProvider, cancellationToken)), "EventLogDatabaseStorage");
		this.dbProvider = dbProvider;
		this.cancellationToken = cancellationToken;
	}
	
	private void EnqueueItem(Guid eventGuid, DateTime utcTime, Guid? agentGuid, EventLogEventType eventType, string subjectId, Dictionary<string, object?>? extra = null) {
		databaseStorageActor.Tell(new EventLogDatabaseStorageActor.StoreEventCommand(eventGuid, utcTime, agentGuid, eventType, subjectId, extra));
	}
	
	public async Task<Result<ImmutableArray<EventLogItem>, UserActionFailure>> GetMostRecentItems(LoggedInUser loggedInUser, int count) {
		if (!loggedInUser.CheckPermission(Permission.ViewEvents)) {
			return UserActionFailure.NotAuthorized;
		}
		
		var accessibleAgentGuids = controllerState.AgentsByGuid.Keys.Where(loggedInUser.HasAccessToAgent).ToHashSet();
		
		await using var db = dbProvider.Get();
		
		return await db.EventLog
		               .AsQueryable()
		               .OrderByDescending(static el => el.UtcTime)
		               .Where(el => el.AgentGuid == null || accessibleAgentGuids.Contains(el.AgentGuid.Value))
		               .Take(count)
		               .AsAsyncEnumerable()
		               .Select(static el => new EventLogItem(el.UtcTime, el.AgentGuid, el.EventType, el.SubjectType, el.SubjectId, el.Data?.RootElement.ToString()))
		               .ToImmutableArrayAsync(cancellationToken);
	}
}
