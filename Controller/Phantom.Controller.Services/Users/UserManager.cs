using Microsoft.EntityFrameworkCore;
using Phantom.Common.Data;
using Phantom.Common.Data.Web.Users;
using Phantom.Controller.Database;
using Phantom.Controller.Database.Entities;
using Phantom.Controller.Database.Extensions;
using Phantom.Controller.Database.Helpers;
using Phantom.Utils.Collections;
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
		
		try {
			var userEntity = new UserEntity(Guid.NewGuid(), username, UserPasswords.Hash(password));
			db.Users.Add(userEntity);
			
			var auditLogWriter = new AuditLogWriter(db, loggedInUser.Guid);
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
	
	public async Task<Result<CreateOrEditUserResult, UserActionFailure>> EditInformation(LoggedInUser loggedInUser, Guid userGuid, NewUserInformation newInformation) {
		if (!loggedInUser.CheckPermission(Permission.EditUsers)) {
			return UserActionFailure.NotAuthorized;
		}
		
		if (User.CheckUsernameRequirements(newInformation.Name) is {} violation) {
			return new CreateOrEditUserResult.Invalid(new UserValidationError.NameIsInvalid(violation));
		}
		
		await using var db = dbProvider.Get();
		
		var userEntity = await db.Users.FindByGuid(userGuid, cancellationToken);
		if (userEntity == null) {
			return new CreateOrEditUserResult.Invalid(new UserValidationError.UserNotFound());
		}
		
		string oldUsername = userEntity.Name;
		
		try {
			if (await db.Users.AnyAsync(u => u.Name == newInformation.Name && u.UserGuid != userGuid)) {
				return new CreateOrEditUserResult.Invalid(new UserValidationError.NameAlreadyExists());
			}
			
			var changes = new AuditLogWriter.UserInformationChanges();
			
			if (userEntity.Name != newInformation.Name) {
				userEntity.Name = changes.NewUsername = newInformation.Name;
			}
			
			if (changes.IsEmpty) {
				return new CreateOrEditUserResult.Success();
			}
			
			var auditLogWriter = new AuditLogWriter(db, loggedInUser.Guid);
			auditLogWriter.UserInformationEdited(userEntity, changes);
			
			await db.SaveChangesAsync();
			await NotifyControllerStateAfterCreateOrUpdate(db, userEntity, wasCreated: false);
			
			Logger.Information("Updated user \"{Username}\" (GUID {Guid}).", oldUsername, userGuid);
			return new CreateOrEditUserResult.Success();
		} catch (Exception e) {
			Logger.Error(e, "Could not update user \"{Username}\" (GUID {Guid}).", oldUsername, userGuid);
			return UserActionFailure.UnknownError;
		}
	}
	
	public async Task<Result<CreateOrEditUserResult, UserActionFailure>> EditPermissions(LoggedInUser loggedInUser, Guid userGuid, NewUserPermissions newPermissions) {
		if (!loggedInUser.CheckPermission(Permission.EditUsers)) {
			return UserActionFailure.NotAuthorized;
		}
		
		await using var db = dbProvider.Get();
		
		var userEntity = await db.Users
		                         .AsSplitQuery()
		                         .Include(static u => u.Roles)
		                         .Include(static u => u.Agents)
		                         .SingleOrDefaultAsync(u => u.UserGuid == userGuid);
		
		if (userEntity == null) {
			return new CreateOrEditUserResult.Invalid(new UserValidationError.UserNotFound());
		}
		
		try {
			var changes = new AuditLogWriter.UserPermissionChanges();
			
			if (!userEntity.RoleGuids.SetEquals(newPermissions.RoleGuids)) {
				userEntity.Roles.ReplaceContents(await db.Roles.Where(r => newPermissions.RoleGuids.Contains(r.RoleGuid)).ToListAsync());
				changes.NewRoleGuids = userEntity.RoleGuids;
			}
			
			if (!userEntity.AgentAccessSet.IsEquivalentTo(new AgentAccessSet(newPermissions.AgentAccessSetIsInclusive, newPermissions.AgentGuids))) {
				userEntity.AgentAccessSetIsInclusive = newPermissions.AgentAccessSetIsInclusive;
				userEntity.Agents.ReplaceContents(await db.Agents.Where(a => newPermissions.AgentGuids.Contains(a.AgentGuid)).ToListAsync());
				changes.NewAgentAccessSet = userEntity.AgentAccessSet;
			}
			
			if (changes.IsEmpty) {
				return new CreateOrEditUserResult.Success();
			}
			
			var auditLogWriter = new AuditLogWriter(db, loggedInUser.Guid);
			auditLogWriter.UserPermissionsEdited(userEntity, changes);
			
			await db.SaveChangesAsync();
			await NotifyControllerStateAfterCreateOrUpdate(db, userEntity, wasCreated: false);
			
			Logger.Information("Updated permissions for user \"{Username}\" (GUID {Guid}).", userEntity.Name, userEntity.UserGuid);
			return new CreateOrEditUserResult.Success();
		} catch (Exception e) {
			Logger.Error(e, "Could not update permissions for user \"{Username}\" (GUID {Guid}).", userEntity.Name, userEntity.UserGuid);
			return UserActionFailure.UnknownError;
		}
	}
	
	public async Task NotifyControllerStateAfterCreateOrUpdate(ApplicationDbContext db, UserEntity userEntity, bool wasCreated) {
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
		
		try {
			db.Users.Remove(user);
			
			var auditLogWriter = new AuditLogWriter(db, loggedInUser.Guid);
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
