using System.Collections.Immutable;
using Phantom.Common.Data;
using Phantom.Common.Data.Web.Users;
using Phantom.Common.Messages.Web.ToController;
using Phantom.Utils.Events;
using Phantom.Web.Services.Authentication;
using Phantom.Web.Services.Rpc;

namespace Phantom.Web.Services.Users;

using UserDictionary = ImmutableDictionary<Guid, User>;

public sealed class UserManager(ControllerConnection controllerConnection, UserSessionRefreshManager sessionRefreshManager) {
	private readonly SimpleObservableState<UserDictionary> users = new (UserDictionary.Empty);
	
	public EventSubscribers<UserDictionary> UsersChanged => users.Subs;
	
	internal void RefreshUsers(ImmutableArray<User> newUsers) {
		var oldUserDictionary = users.Value;
		var newUserDictionary = newUsers.ToImmutableDictionary(static user => user.UserGuid);
		users.SetTo(newUserDictionary);
		
		RefreshUserSessions(oldUserDictionary, newUserDictionary);
	}
	
	private void RefreshUserSessions(UserDictionary oldUsers, UserDictionary newUsers) {
		HashSet<Guid> userGuidsToRefresh = [];
		
		foreach (var (guid, oldUser) in oldUsers) {
			if (!newUsers.TryGetValue(guid, out var newUser) || newUser.HasDifferentPermissions(oldUser)) {
				userGuidsToRefresh.Add(guid);
			}
		}
		
		foreach (var userGuid in userGuidsToRefresh) {
			sessionRefreshManager.RefreshUser(userGuid);
		}
	}
	
	public UserDictionary GetAll() {
		return users.Value;
	}
	
	public async Task<Result<CreateOrEditUserResult, UserActionFailure>> Create(AuthenticatedUser? authenticatedUser, string username, string password, CancellationToken cancellationToken) {
		if (authenticatedUser != null && authenticatedUser.User.CheckPermission(Permission.EditUsers)) {
			return await controllerConnection.Send<CreateUserMessage, Result<CreateOrEditUserResult, UserActionFailure>>(new CreateUserMessage(authenticatedUser.Token, username, password), cancellationToken);
		}
		else {
			return UserActionFailure.NotAuthorized;
		}
	}
	
	public async Task<Result<CreateOrEditUserResult, UserActionFailure>> Edit(AuthenticatedUser? authenticatedUser, Guid userGuid, string username, CancellationToken cancellationToken) {
		if (authenticatedUser == null || !authenticatedUser.User.CheckPermission(Permission.EditUsers)) {
			return UserActionFailure.NotAuthorized;
		}
		
		return await controllerConnection.Send<EditUserInformationMessage, Result<CreateOrEditUserResult, UserActionFailure>>(new EditUserInformationMessage(authenticatedUser.Token, userGuid, username), cancellationToken);
	}
	
	public async Task<Result<DeleteUserResult, UserActionFailure>> DeleteByGuid(AuthenticatedUser? authenticatedUser, Guid userGuid, CancellationToken cancellationToken) {
		if (authenticatedUser == null || !authenticatedUser.User.CheckPermission(Permission.EditUsers)) {
			return UserActionFailure.NotAuthorized;
		}
		
		return await controllerConnection.Send<DeleteUserMessage, Result<DeleteUserResult, UserActionFailure>>(new DeleteUserMessage(authenticatedUser.Token, userGuid), cancellationToken);
	}
}
