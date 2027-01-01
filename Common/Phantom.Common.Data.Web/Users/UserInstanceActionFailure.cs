using MessagePack;
using Phantom.Common.Data.Replies;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
[UnionTag<User>(0)]
[UnionTag<Instance>(1)]
public abstract record UserInstanceActionFailure {
	private UserInstanceActionFailure() {}
	
	[MessagePackObject]
	public sealed record User([property: Key(0)] UserActionFailure Failure) : UserInstanceActionFailure;
	
	[MessagePackObject]
	public sealed record Instance([property: Key(0)] InstanceActionFailure Failure) : UserInstanceActionFailure;
	
	public static implicit operator UserInstanceActionFailure(UserActionFailure failure) {
		return new User(failure);
	}
	
	public static implicit operator UserInstanceActionFailure(InstanceActionFailure failure) {
		return new Instance(failure);
	}
}
