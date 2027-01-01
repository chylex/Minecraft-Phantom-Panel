using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
[UnionTag<Success>(0)]
[UnionTag<CreationFailed>(1)]
[UnionTag<UpdatingFailed>(2)]
[UnionTag<AddingToRoleFailed>(3)]
[UnionTag<UnknownError>(4)]
public abstract record CreateOrUpdateAdministratorUserResult {
	private CreateOrUpdateAdministratorUserResult() {}
	
	[MessagePackObject]
	public sealed record Success : CreateOrUpdateAdministratorUserResult;
	
	[MessagePackObject]
	public sealed record CreationFailed([property: Key(0)] UserValidationError Error) : CreateOrUpdateAdministratorUserResult;
	
	[MessagePackObject]
	public sealed record UpdatingFailed([property: Key(0)] SetUserPasswordError Error) : CreateOrUpdateAdministratorUserResult;
	
	[MessagePackObject]
	public sealed record AddingToRoleFailed : CreateOrUpdateAdministratorUserResult;
	
	[MessagePackObject]
	public sealed record UnknownError : CreateOrUpdateAdministratorUserResult;
}
