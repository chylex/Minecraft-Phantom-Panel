using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
[UnionTag<TooShort>(0)]
[UnionTag<MustContainLowercaseLetter>(1)]
[UnionTag<MustContainUppercaseLetter>(2)]
[UnionTag<MustContainDigit>(3)]
public abstract record PasswordRequirementViolation {
	private PasswordRequirementViolation() {}
	
	[MessagePackObject]
	public sealed record TooShort([property: Key(0)] int MinimumLength) : PasswordRequirementViolation;
	
	[MessagePackObject]
	public sealed record MustContainLowercaseLetter : PasswordRequirementViolation;
	
	[MessagePackObject]
	public sealed record MustContainUppercaseLetter : PasswordRequirementViolation;
	
	[MessagePackObject]
	public sealed record MustContainDigit : PasswordRequirementViolation;
}
