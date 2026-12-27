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
	
	public ICollection<PermissionEntity> ExplicitPermissions { get; } = [];
	public ICollection<RoleEntity> Roles { get; } = [];
	public ImmutableHashSet<Guid> RoleGuids => Roles.Select(static r => r.RoleGuid).ToImmutableHashSet();
	
	public bool AgentAccessSetIsInclusive { get; set; } = false;
	public ICollection<AgentEntity> Agents { get; } = [];
	public ImmutableHashSet<Guid> AgentGuids => Agents.Select(static a => a.AgentGuid).ToImmutableHashSet();
	public AgentAccessSet AgentAccessSet => new (AgentAccessSetIsInclusive, AgentGuids);
	
	public sealed record View(
		Guid UserGuid,
		string Name,
		string PasswordHash,
		ImmutableHashSet<string> ExplicitPermissionIds,
		ImmutableHashSet<string> RolePermissionIds,
		ImmutableHashSet<Guid> RoleGuids,
		bool AgentAccessSetIsInclusive,
		ImmutableHashSet<Guid> AgentGuids
	) {
		public User ToUser() {
			return new User(
				UserGuid,
				Name,
				new PermissionSet(ExplicitPermissionIds.Union(RolePermissionIds)),
				RoleGuids,
				new AgentAccessSet(AgentAccessSetIsInclusive, AgentGuids)
			);
		}
	}
}
