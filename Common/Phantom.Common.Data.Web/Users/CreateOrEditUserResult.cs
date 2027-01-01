using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
[UnionTag<Success>(0)]
[UnionTag<Invalid>(1)]
public closed record CreateOrEditUserResult {
	private CreateOrEditUserResult() {}
	
	[MessagePackObject]
	public sealed record Success : CreateOrEditUserResult;
	
	[MessagePackObject]
	public sealed record Invalid([property: Key(0)] UserValidationError Error) : CreateOrEditUserResult;
}
