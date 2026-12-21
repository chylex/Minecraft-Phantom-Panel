using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Phantom.Common.Data.Web.Users;

namespace Phantom.Controller.Database.Entities;

[Table("Users", Schema = "identity")]
public sealed class UserEntity(Guid userGuid, string name, string passwordHash) {
	[Key]
	public Guid UserGuid { get; init; } = userGuid;
	
	[MaxLength(User.MaxUserNameLength)]
	public string Name { get; set; } = name;
	
	[MaxLength(255)]
	public string PasswordHash { get; set; } = passwordHash;
	
	public ICollection<RoleEntity> Roles { get; } = [];
	public ICollection<PermissionEntity> ExplicitPermissions { get; } = [];
	public ICollection<AgentEntity> ManagedAgents { get; } = [];
	
	public sealed record View(
		Guid UserGuid,
		string Name,
		string PasswordHash,
		ImmutableHashSet<string> ExplicitPermissionIds,
		ImmutableHashSet<string> RolePermissionIds,
		ImmutableHashSet<Guid> RoleGuids,
		ImmutableHashSet<Guid> ManagedAgentGuids
	) {
		public User ToUser() {
			return new User(
				UserGuid,
				Name,
				new PermissionSet(ExplicitPermissionIds.Union(RolePermissionIds)),
				RoleGuids,
				ManagedAgentGuids
			);
		}
	}
}
