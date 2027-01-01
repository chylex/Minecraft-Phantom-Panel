using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
[UnionTag<IsEmpty>(0)]
[UnionTag<TooLong>(1)]
public abstract record UsernameRequirementViolation {
	private UsernameRequirementViolation() {}
	
	[MessagePackObject]
	public sealed record IsEmpty : UsernameRequirementViolation;
	
	[MessagePackObject]
	public sealed record TooLong([property: Key(0)] int MaxLength) : UsernameRequirementViolation;
}
