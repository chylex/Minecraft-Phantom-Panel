using System.Collections.Immutable;
using MemoryPack;

namespace Phantom.Common.Data.Web.Users;

[MemoryPackable(GenerateType.VersionTolerant)]
public sealed partial record User(
	[property: MemoryPackOrder(0)] Guid UserGuid,
	[property: MemoryPackOrder(1)] string Name,
	[property: MemoryPackOrder(2)] PermissionSet Permissions,
	[property: MemoryPackOrder(3)] ImmutableHashSet<Guid> RoleGuids,
	[property: MemoryPackOrder(4)] ImmutableHashSet<Guid> ManagedAgentGuids
) {
	public const int MaxUserNameLength = 40;
	public const int MinimumPasswordLength = 16;
	
	public bool HasDifferentPermissions(User oldUser) {
		return !Permissions.SetEquals(oldUser.Permissions) || !ManagedAgentGuids.SetEquals(oldUser.ManagedAgentGuids);
	}
	
	public bool CheckPermission(Permission permission) {
		return Permissions.Check(permission);
	}
	
	public bool HasAccessToAgent(Guid agentGuid) {
		return ManagedAgentGuids.Contains(agentGuid) || Permissions.Check(Permission.ManageAllAgents);
	}
	
	public ImmutableHashSet<Guid> FilterAccessibleAgentGuids(ImmutableHashSet<Guid> agentGuids) {
		return Permissions.Check(Permission.ManageAllAgents) ? agentGuids : agentGuids.Intersect(ManagedAgentGuids);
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
