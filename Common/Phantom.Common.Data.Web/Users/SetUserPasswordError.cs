using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
[UnionTag<UserNotFound>(0)]
[UnionTag<PasswordIsInvalid>(1)]
[UnionTag<UnknownError>(2)]
public abstract record SetUserPasswordError {
	private SetUserPasswordError() {}
	
	[MessagePackObject]
	public sealed record UserNotFound : SetUserPasswordError;
	
	[MessagePackObject]
	public sealed record PasswordIsInvalid([property: Key(0)] ImmutableArray<PasswordRequirementViolation> Violations) : SetUserPasswordError;
	
	[MessagePackObject]
	public sealed record UnknownError : SetUserPasswordError;
}
