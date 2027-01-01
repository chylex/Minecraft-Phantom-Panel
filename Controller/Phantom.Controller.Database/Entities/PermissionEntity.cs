using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace Phantom.Controller.Database.Entities;

[Table("Permissions", Schema = "identity")]
public sealed class PermissionEntity(string id) {
	[Key]
	[MaxLength(64)]
	[SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
	public string Id { get; init; } = id;
}
