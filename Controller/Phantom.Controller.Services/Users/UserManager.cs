using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;
using Phantom.Common.Data;
using Phantom.Common.Data.Web.Users;
using Phantom.Controller.Database;
using Phantom.Controller.Database.Entities;
using Phantom.Controller.Database.Extensions;
using Phantom.Controller.Database.Helpers;
using Phantom.Utils.Logging;
using Serilog;

namespace Phantom.Controller.Services.Users;

sealed class UserManager(
	ControllerState controllerState,
	IDbContextProvider dbProvider,
	CancellationToken cancellationToken
) {
	private static readonly ILogger Logger = PhantomLogger.Create<UserManager>();
	
	public async Task Initialize() {
		await using var db = dbProvider.Get();
		
		var usersQuery = db.Users
		                   .SelectUserView()
		                   .Select(static view => view.ToUser())
		                   .AsAsyncEnumerable();
		
		await foreach (var user in usersQuery.WithCancellation(cancellationToken)) {
			controllerState.UpdateUser(user);
		}
	}
	
	public async Task<CreateOrUpdateAdministratorUserResult> CreateOrUpdateAdministrator(string username, string password) {
		if (User.CheckUsernameRequirements(username) is {} violation) {
			return new CreateOrUpdateAdministratorUserResult.CreationFailed(new UserValidationError.NameIsInvalid(violation));
		}
		
		if (User.CheckPasswordRequirements(password) is {} violations) {
			return new CreateOrUpdateAdministratorUserResult.UpdatingFailed(new SetUserPasswordError.PasswordIsInvalid(violations));
		}
		
		await using var db = dbProvider.Get();
		var auditLogWriter = new AuditLogWriter(db, currentUserGuid: null);
		
		try {
			var userEntity = await db.Users.SingleOrDefaultAsync(u => u.Name == username);
			bool wasCreated = userEntity == null;
			
			if (userEntity == null) {
				userEntity = new UserEntity(Guid.NewGuid(), username, UserPasswords.Hash(password));
				db.Users.Add(userEntity);
				auditLogWriter.AdministratorUserCreated(userEntity);
			}
			else {
				userEntity.PasswordHash = UserPasswords.Hash(password);
				auditLogWriter.AdministratorUserModified(userEntity);
			}
			
			var role = await db.Roles.FindByGuid(Role.Administrator.Guid, cancellationToken);
			if (role == null) {
				return new CreateOrUpdateAdministratorUserResult.AddingToRoleFailed();
			}
			
			userEntity.Roles.Add(role);
			
			await db.SaveChangesAsync();
			await NotifyControllerStateAfterCreateOrUpdate(db, userEntity, wasCreated);
			
			// ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
			if (wasCreated) {
				Logger.Information("Created administrator user \"{Username}\" (GUID {Guid}).", username, userEntity.UserGuid);
			}
			else {
				Logger.Information("Updated administrator user \"{Username}\" (GUID {Guid}).", username, userEntity.UserGuid);
			}
			
			return new CreateOrUpdateAdministratorUserResult.Success();
		} catch (Exception e) {
			Logger.Error(e, "Could not create or update administrator user \"{Username}\".", username);
			return new CreateOrUpdateAdministratorUserResult.UnknownError();
		}
	}
	
	public async Task<Result<CreateOrEditUserResult, UserActionFailure>> Create(LoggedInUser loggedInUser, string username, string password) {
		if (!loggedInUser.CheckPermission(Permission.EditUsers)) {
			return UserActionFailure.NotAuthorized;
		}
		
		if (User.CheckUsernameRequirements(username) is {} violation) {
			return new CreateOrEditUserResult.Invalid(new UserValidationError.NameIsInvalid(violation));
		}
		
		if (User.CheckPasswordRequirements(password) is {} violations) {
			return new CreateOrEditUserResult.Invalid(new UserValidationError.PasswordIsInvalid(violations));
		}
		
		await using var db = dbProvider.Get();
		
		if (await db.Users.AnyAsync(u => u.Name == username)) {
			return new CreateOrEditUserResult.Invalid(new UserValidationError.NameAlreadyExists());
		}
		
		var auditLogWriter = new AuditLogWriter(db, loggedInUser.Guid);
		try {
			var userEntity = new UserEntity(Guid.NewGuid(), username, UserPasswords.Hash(password));
			db.Users.Add(userEntity);
			auditLogWriter.UserCreated(userEntity);
			
			await db.SaveChangesAsync();
			await NotifyControllerStateAfterCreateOrUpdate(db, userEntity, wasCreated: true);
			
			Logger.Information("Created user \"{Username}\" (GUID {Guid}).", username, userEntity.UserGuid);
			return new CreateOrEditUserResult.Success();
		} catch (Exception e) {
			Logger.Error(e, "Could not create user \"{Username}\".", username);
			return UserActionFailure.UnknownError;
		}
	}
	
	public async Task<Result<CreateOrEditUserResult, UserActionFailure>> Edit(LoggedInUser loggedInUser, Guid userGuid, string newUsername) {
		if (!loggedInUser.CheckPermission(Permission.EditUsers)) {
			return UserActionFailure.NotAuthorized;
		}
		
		if (User.CheckUsernameRequirements(newUsername) is {} violation) {
			return new CreateOrEditUserResult.Invalid(new UserValidationError.NameIsInvalid(violation));
		}
		
		await using var db = dbProvider.Get();
		var auditLogWriter = new AuditLogWriter(db, loggedInUser.Guid);
		
		var userEntity = await db.Users.FindByGuid(userGuid, cancellationToken);
		if (userEntity == null) {
			return new CreateOrEditUserResult.Invalid(new UserValidationError.UserNotFound());
		}
		
		string oldUsername = userEntity.Name;
		
		try {
			if (await db.Users.AnyAsync(u => u.Name == newUsername && u.UserGuid != userGuid)) {
				return new CreateOrEditUserResult.Invalid(new UserValidationError.NameAlreadyExists());
			}
			
			userEntity.Name = newUsername;
			auditLogWriter.UserEdited(userEntity);
			
			await db.SaveChangesAsync();
			await NotifyControllerStateAfterCreateOrUpdate(db, userEntity, wasCreated: false);
			
			Logger.Information("Updated user \"{Username}\" (GUID {Guid}).", oldUsername, userGuid);
			return new CreateOrEditUserResult.Success();
		} catch (Exception e) {
			Logger.Error(e, "Could not update user \"{Username}\" (GUID {Guid}).", oldUsername, userGuid);
			return UserActionFailure.UnknownError;
		}
	}
	
	public async Task<Result<ChangeUserRolesResult, UserActionFailure>> ChangeUserRoles(LoggedInUser loggedInUser, Guid userGuid, ImmutableHashSet<Guid> addToRoleGuids, ImmutableHashSet<Guid> removeFromRoleGuids) {
		if (!loggedInUser.CheckPermission(Permission.EditUsers)) {
			return UserActionFailure.NotAuthorized;
		}
		
		await using var db = dbProvider.Get();
		
		var userEntity = await db.Users.Include(static u => u.Roles).SingleOrDefaultAsync(u => u.UserGuid == userGuid);
		if (userEntity == null) {
			return new ChangeUserRolesResult(ImmutableHashSet<Guid>.Empty, ImmutableHashSet<Guid>.Empty);
		}
		
		var roleGuids = addToRoleGuids.Union(removeFromRoleGuids);
		var roleEntitiesByGuid = await db.Roles.Where(r => roleGuids.Contains(r.RoleGuid)).ToDictionaryByGuid();
		
		var auditLogWriter = new AuditLogWriter(db, loggedInUser.Guid);
		
		var addedToRoleGuids = ImmutableHashSet.CreateBuilder<Guid>();
		var addedToRoleNames = new List<string>();
		
		var removedFromRoleGuids = ImmutableHashSet.CreateBuilder<Guid>();
		var removedFromRoleNames = new List<string>();
		
		try {
			foreach (var roleGuid in addToRoleGuids) {
				if (roleEntitiesByGuid.TryGetValue(roleGuid, out var role)) {
					userEntity.Roles.Add(role);
					addedToRoleGuids.Add(roleGuid);
					addedToRoleNames.Add(role.Name);
				}
			}
			
			foreach (var roleGuid in removeFromRoleGuids) {
				if (roleEntitiesByGuid.TryGetValue(roleGuid, out var role)) {
					userEntity.Roles.Remove(role);
					removedFromRoleGuids.Add(roleGuid);
					removedFromRoleNames.Add(role.Name);
				}
			}
			
			auditLogWriter.UserRolesChanged(userEntity, addedToRoleNames, removedFromRoleNames);
			
			await db.SaveChangesAsync();
			await NotifyControllerStateAfterCreateOrUpdate(db, userEntity, wasCreated: false);
			
			Logger.Information("Changed roles for user \"{Username}\" (GUID {Guid}).", userEntity.Name, userEntity.UserGuid);
			return new ChangeUserRolesResult(addedToRoleGuids.ToImmutable(), removedFromRoleGuids.ToImmutable());
		} catch (Exception e) {
			Logger.Error(e, "Could not change roles for user \"{Username}\" (GUID {Guid}).", userEntity.Name, userEntity.UserGuid);
			return new ChangeUserRolesResult(ImmutableHashSet<Guid>.Empty, ImmutableHashSet<Guid>.Empty);
		}
	}
	
	private async Task NotifyControllerStateAfterCreateOrUpdate(ApplicationDbContext db, UserEntity userEntity, bool wasCreated) {
		var userView = await db.Users.SelectUserViewByGuid(userEntity.UserGuid);
		if (userView != null) {
			controllerState.UpdateUser(userView.ToUser());
		}
		else if (wasCreated) {
			Logger.Error("Could not find newly created user \"{Username}\" (GUID {Guid}).", userEntity.Name, userEntity.UserGuid);
		}
		else {
			Logger.Error("Could not find updated user \"{Username}\" (GUID {Guid}).", userEntity.Name, userEntity.UserGuid);
		}
	}
	
	public async Task<Result<DeleteUserResult, UserActionFailure>> DeleteByGuid(LoggedInUser loggedInUser, Guid userGuid) {
		if (!loggedInUser.CheckPermission(Permission.EditUsers)) {
			return UserActionFailure.NotAuthorized;
		}
		
		await using var db = dbProvider.Get();
		
		var user = await db.Users.FindByGuid(userGuid, cancellationToken);
		if (user == null) {
			return DeleteUserResult.NotFound;
		}
		
		var auditLogWriter = new AuditLogWriter(db, loggedInUser.Guid);
		try {
			db.Users.Remove(user);
			auditLogWriter.UserDeleted(user);
			
			await db.SaveChangesAsync();
			
			controllerState.ForgetUser(userGuid);
			
			Logger.Information("Deleted user \"{Username}\" (GUID {Guid}).", user.Name, user.UserGuid);
			return DeleteUserResult.Deleted;
		} catch (Exception e) {
			Logger.Error(e, "Could not delete user \"{Username}\" (GUID {Guid}).", user.Name, user.UserGuid);
			return DeleteUserResult.Failed;
		}
	}
}
