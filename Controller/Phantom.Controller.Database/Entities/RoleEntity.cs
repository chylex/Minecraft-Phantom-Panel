using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Phantom.Controller.Database.Entities;

[Table("Roles", Schema = "identity")]
public sealed class RoleEntity(Guid roleGuid, string name) {
	[Key]
	public Guid RoleGuid { get; init; } = roleGuid;
	
	[MaxLength(255)]
	public string Name { get; init; } = name;
	
	public ICollection<PermissionEntity> Permissions { get; } = [];
}
