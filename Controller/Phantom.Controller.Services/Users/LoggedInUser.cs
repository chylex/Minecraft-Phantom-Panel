using System.Collections.Immutable;
using Phantom.Common.Data.Web.Users;

namespace Phantom.Controller.Services.Users;

readonly record struct LoggedInUser(User? AuthenticatedUser) {
	public Guid? Guid => AuthenticatedUser?.UserGuid;
	
	public bool CheckPermission(Permission permission) {
		return AuthenticatedUser is {} info && info.CheckPermission(permission);
	}
	
	public bool HasAccessToAgent(Guid agentGuid) {
		return AuthenticatedUser is {} info && info.HasAccessToAgent(agentGuid);
	}
	
	public ImmutableHashSet<Guid> FilterAccessibleAgentGuids(ImmutableHashSet<Guid> agentGuids) {
		return AuthenticatedUser is {} info ? info.FilterAccessibleAgentGuids(agentGuids) : ImmutableHashSet<Guid>.Empty;
	}
}
