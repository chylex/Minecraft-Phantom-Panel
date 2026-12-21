using MemoryPack;

namespace Phantom.Common.Data.Web.Users;

[MemoryPackable]
[MemoryPackUnion(tag: 0, typeof(Success))]
[MemoryPackUnion(tag: 1, typeof(Invalid))]
public closed partial record CreateOrEditUserResult {
	private CreateOrEditUserResult() {}
	
	[MemoryPackable(GenerateType.VersionTolerant)]
	public sealed partial record Success : CreateOrEditUserResult;
	
	[MemoryPackable(GenerateType.VersionTolerant)]
	public sealed partial record Invalid([property: MemoryPackOrder(0)] UserValidationError Error) : CreateOrEditUserResult;
}
