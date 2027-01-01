using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
public sealed record User(
	[property: Key(0)] Guid UserGuid,
	[property: Key(1)] string Name,
	[property: Key(2)] PermissionSet Permissions,
	[property: Key(3)] ImmutableHashSet<Guid> RoleGuids,
	[property: Key(4)] AgentAccessSet AgentAccess
) {
	public const int MaxUserNameLength = 40;
	public const int MinimumPasswordLength = 16;
	
	public bool HasDifferentPermissions(User oldUser) {
		return !Permissions.IsEquivalentTo(oldUser.Permissions) || !AgentAccess.IsEquivalentTo(oldUser.AgentAccess);
	}
	
	public bool CheckPermission(Permission permission) {
		return Permissions.Check(permission);
	}
	
	public bool HasAccessToAgent(Guid agentGuid) {
		return AgentAccess.AllowsAccessTo(agentGuid);
	}
	
	public static UsernameRequirementViolation? CheckUsernameRequirements(string username) {
		if (string.IsNullOrWhiteSpace(username)) {
			return new UsernameRequirementViolation.IsEmpty();
		}
		else if (username.Length > MaxUserNameLength) {
			return new UsernameRequirementViolation.TooLong(MaxUserNameLength);
		}
		else {
			return null;
		}
	}
	
	public static ImmutableArray<PasswordRequirementViolation>? CheckPasswordRequirements(string password) {
		var violations = ImmutableArray.CreateBuilder<PasswordRequirementViolation>();
		
		if (password.Length < MinimumPasswordLength) {
			violations.Add(new PasswordRequirementViolation.TooShort(MinimumPasswordLength));
		}
		
		if (!password.Any(char.IsLower)) {
			violations.Add(new PasswordRequirementViolation.MustContainLowercaseLetter());
		}
		
		if (!password.Any(char.IsUpper)) {
			violations.Add(new PasswordRequirementViolation.MustContainUppercaseLetter());
		}
		
		if (!password.Any(char.IsDigit)) {
			violations.Add(new PasswordRequirementViolation.MustContainDigit());
		}
		
		return violations.Count == 0 ? null : violations.ToImmutable();
	}
}
