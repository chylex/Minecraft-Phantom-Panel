using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject(AllowPrivate = true)]
public sealed partial class PermissionSet(ImmutableHashSet<string> permissionIds) {
	public static PermissionSet None { get; } = new (ImmutableHashSet<string>.Empty);
	
	[Key(0)]
	private readonly ImmutableHashSet<string> permissionIds = permissionIds;
	
	public bool Check(Permission? permission) {
		while (permission != null) {
			if (!permissionIds.Contains(permission.Id)) {
				return false;
			}
			
			permission = permission.Parent;
		}
		
		return true;
	}
	
	public bool IsEquivalentTo(PermissionSet other) {
		return permissionIds.SetEquals(other.permissionIds);
	}
}
