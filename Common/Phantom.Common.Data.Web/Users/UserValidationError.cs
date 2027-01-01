using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
[UnionTag<UserNotFound>(0)]
[UnionTag<NameAlreadyExists>(1)]
[UnionTag<NameIsInvalid>(2)]
[UnionTag<PasswordIsInvalid>(3)]
public closed record UserValidationError {
	private UserValidationError() {}
	
	[MessagePackObject]
	public sealed record UserNotFound : UserValidationError;
	
	[MessagePackObject]
	public sealed record NameAlreadyExists : UserValidationError;
	
	[MessagePackObject]
	public sealed record NameIsInvalid([property: Key(0)] UsernameRequirementViolation Violation) : UserValidationError;
	
	[MessagePackObject]
	public sealed record PasswordIsInvalid([property: Key(0)] ImmutableArray<PasswordRequirementViolation> Violations) : UserValidationError;
}
