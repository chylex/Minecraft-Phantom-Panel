using System.Collections.Immutable;
using Phantom.Common.Data.Web.AuditLog;
using Phantom.Common.Data.Web.Users;
using Phantom.Controller.Database.Entities;

namespace Phantom.Controller.Database.Helpers;

public sealed class AuditLogWriter(ApplicationDbContext db, Guid? currentUserGuid) {
	private void AddItem(AuditLogEventType eventType, string subjectId, Dictionary<string, object?>? extra = null) {
		db.AuditLog.Add(new AuditLogEntity(currentUserGuid, eventType, subjectId, extra));
	}
	
	public void UserLoggedIn() {
		if (!currentUserGuid.HasValue) {
			throw new InvalidOperationException("Cannot add a login event without a user");
		}
		
		AddItem(AuditLogEventType.UserLoggedIn, currentUserGuid.Value.ToString());
	}
	
	public void UserLoggedOut(Guid userGuid) {
		AddItem(AuditLogEventType.UserLoggedOut, userGuid.ToString());
	}
	
	public void AdministratorUserCreated(UserEntity user) {
		AddItem(AuditLogEventType.AdministratorUserCreated, user.UserGuid.ToString());
	}
	
	public void AdministratorUserModified(UserEntity user) {
		AddItem(AuditLogEventType.AdministratorUserCreated, user.UserGuid.ToString());
	}
	
	public void UserCreated(UserEntity user) {
		AddItem(AuditLogEventType.UserCreated, user.UserGuid.ToString());
	}
	
	public void UserInformationEdited(UserEntity user, UserInformationChanges changes) {
		var extra = new Dictionary<string, object?>();
		
		if (changes.NewUsername is {} newUsername) {
			extra["username"] = newUsername;
		}
		
		AddItem(AuditLogEventType.UserEdited, user.UserGuid.ToString(), extra);
	}
	
	public record struct UserInformationChanges(string? NewUsername) {
		public bool IsEmpty => NewUsername is null;
	}
	
	public void UserPermissionsEdited(UserEntity user, UserPermissionChanges changes) {
		var extra = new Dictionary<string, object?>();
		
		if (changes.NewRoleGuids is {} newRoleGuids) {
			extra["roles"] = newRoleGuids.Order().ToImmutableArray();
		}
		
		if (changes.NewAgentAccessSet is {} newAgentAccessSet) {
			extra["agentAccess"] = new Dictionary<string, object?> {
				{ "mode", newAgentAccessSet.IsInclusive ? "inclusive" : "exclusive" },
				{ "agents", newAgentAccessSet.AgentGuids },
			};
		}
		
		AddItem(AuditLogEventType.UserEdited, user.UserGuid.ToString(), extra);
	}
	
	public record struct UserPermissionChanges(ImmutableHashSet<Guid>? NewRoleGuids, AgentAccessSet? NewAgentAccessSet) {
		public bool IsEmpty => NewRoleGuids is null && NewAgentAccessSet is null;
	}
	
	public void UserDeleted(UserEntity user) {
		AddItem(AuditLogEventType.UserDeleted, user.UserGuid.ToString(), new Dictionary<string, object?> {
			{ "username", user.Name },
		});
	}
	
	public void AgentCreated(Guid agentGuid) {
		AddItem(AuditLogEventType.AgentCreated, agentGuid.ToString());
	}
	
	public void AgentEdited(Guid agentGuid) {
		AddItem(AuditLogEventType.AgentEdited, agentGuid.ToString());
	}
	
	public void InstanceCreated(Guid instanceGuid) {
		AddItem(AuditLogEventType.InstanceCreated, instanceGuid.ToString());
	}
	
	public void InstanceEdited(Guid instanceGuid) {
		AddItem(AuditLogEventType.InstanceEdited, instanceGuid.ToString());
	}
	
	public void InstanceLaunched(Guid instanceGuid) {
		AddItem(AuditLogEventType.InstanceLaunched, instanceGuid.ToString());
	}
	
	public void InstanceCommandExecuted(Guid instanceGuid, string command) {
		AddItem(AuditLogEventType.InstanceCommandExecuted, instanceGuid.ToString(), new Dictionary<string, object?> {
			{ "command", command },
		});
	}
	
	public void InstanceStopped(Guid instanceGuid) {
		AddItem(AuditLogEventType.InstanceStopped, instanceGuid.ToString());
	}
}
