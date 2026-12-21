using System.Collections.Immutable;
using System.Security.Cryptography;
using Phantom.Common.Data;
using Phantom.Common.Data.Web.Users;
using Phantom.Controller.Database;
using Phantom.Controller.Database.Extensions;
using Phantom.Controller.Database.Helpers;

namespace Phantom.Controller.Services.Users;

sealed class UserLoginManager {
	private const int SessionIdBytes = 20;
	
	private readonly IDbContextProvider dbProvider;
	private readonly ControllerState controllerState;
	
	private readonly UserSessionBucket[] sessionBuckets = new UserSessionBucket[256];
	
	public UserLoginManager(IDbContextProvider dbProvider, ControllerState controllerState) {
		this.dbProvider = dbProvider;
		this.controllerState = controllerState;
		
		for (int i = 0; i < sessionBuckets.GetLength(0); i++) {
			sessionBuckets[i] = new UserSessionBucket();
		}
	}
	
	private UserSessionBucket GetSessionBucket(ImmutableArray<byte> token) {
		return sessionBuckets[token[0]];
	}
	
	public async Task<Optional<LogInSuccess>> LogIn(string username, string password) {
		User? user;
		
		await using (var db = dbProvider.Get()) {
			var userView = await db.Users.SelectUserViewByUsername(username);
			if (userView == null || !UserPasswords.Verify(password, userView.PasswordHash)) {
				return default;
			}
			
			user = userView.ToUser();
			
			var auditLogWriter = new AuditLogWriter(db, user.UserGuid);
			auditLogWriter.UserLoggedIn();
			
			await db.SaveChangesAsync();
		}
		
		var authToken = ImmutableArray.Create(RandomNumberGenerator.GetBytes(SessionIdBytes));
		GetSessionBucket(authToken).Add(user.UserGuid, authToken);
		
		return new LogInSuccess(user, authToken);
	}
	
	public async Task LogOut(Guid userGuid, ImmutableArray<byte> authToken) {
		if (!GetSessionBucket(authToken).Remove(userGuid, authToken)) {
			return;
		}
		
		await using var db = dbProvider.Get();
		
		var auditLogWriter = new AuditLogWriter(db, userGuid);
		auditLogWriter.UserLoggedOut(userGuid);
		
		await db.SaveChangesAsync();
	}
	
	public LoggedInUser GetLoggedInUser(ImmutableArray<byte> authToken) {
		var userGuid = GetSessionBucket(authToken).FindUserGuid(authToken);
		return userGuid != null && controllerState.UsersByGuid.TryGetValue(userGuid.Value, out var user) ? new LoggedInUser(user) : default;
	}
	
	public User? GetAuthenticatedUser(Guid userGuid, ImmutableArray<byte> authToken) {
		return GetSessionBucket(authToken).Contains(userGuid, authToken) && controllerState.UsersByGuid.TryGetValue(userGuid, out var user) ? user : null;
	}
	
	private sealed class UserSessionBucket {
		private ImmutableList<UserSession> sessions = ImmutableList<UserSession>.Empty;
		
		public void Add(Guid userGuid, ImmutableArray<byte> authToken) {
			lock (this) {
				var session = new UserSession(userGuid, authToken);
				if (!sessions.Contains(session)) {
					sessions = sessions.Add(session);
				}
			}
		}
		
		public bool Contains(Guid userGuid, ImmutableArray<byte> authToken) {
			lock (this) {
				return sessions.Contains(new UserSession(userGuid, authToken));
			}
		}
		
		public Guid? FindUserGuid(ImmutableArray<byte> authToken) {
			lock (this) {
				return sessions.Find(session => session.AuthTokenEquals(authToken))?.UserGuid;
			}
		}
		
		public bool Remove(Guid userGuid, ImmutableArray<byte> authToken) {
			lock (this) {
				int index = sessions.IndexOf(new UserSession(userGuid, authToken));
				if (index == -1) {
					return false;
				}
				
				sessions = sessions.RemoveAt(index);
				return true;
			}
		}
	}
	
	private sealed record UserSession(Guid UserGuid, ImmutableArray<byte> AuthToken) {
		public bool AuthTokenEquals(ImmutableArray<byte> other) {
			return CryptographicOperations.FixedTimeEquals(AuthToken.AsSpan(), other.AsSpan());
		}
		
		public bool Equals(UserSession? other) {
			if (other is null) {
				return false;
			}
			
			return UserGuid.Equals(other.UserGuid) && AuthTokenEquals(other.AuthToken);
		}
		
		public override int GetHashCode() {
			throw new NotImplementedException();
		}
	}
}
