using System.Collections.Immutable;
using MemoryPack;

namespace Phantom.Common.Data.Web.Users;

[MemoryPackable]
[MemoryPackUnion(tag: 0, typeof(UserNotFound))]
[MemoryPackUnion(tag: 1, typeof(NameAlreadyExists))]
[MemoryPackUnion(tag: 2, typeof(NameIsInvalid))]
[MemoryPackUnion(tag: 3, typeof(PasswordIsInvalid))]
public closed partial record UserValidationError {
	private UserValidationError() {}
	
	[MemoryPackable(GenerateType.VersionTolerant)]
	public sealed partial record UserNotFound : UserValidationError;
	
	[MemoryPackable(GenerateType.VersionTolerant)]
	public sealed partial record NameAlreadyExists : UserValidationError;
	
	[MemoryPackable(GenerateType.VersionTolerant)]
	public sealed partial record NameIsInvalid([property: MemoryPackOrder(0)] UsernameRequirementViolation Violation) : UserValidationError;
	
	[MemoryPackable(GenerateType.VersionTolerant)]
	public sealed partial record PasswordIsInvalid([property: MemoryPackOrder(0)] ImmutableArray<PasswordRequirementViolation> Violations) : UserValidationError;
}
