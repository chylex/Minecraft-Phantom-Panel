using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Data.Web.Users;

[MessagePackObject]
[UnionTag<Success>(0)]
[UnionTag<Failure>(1)]
public closed record LogInResult {
	private LogInResult() {}
	
	[MessagePackObject]
	public sealed record Success(
		[property: Key(0)] User User,
		[property: Key(1)] ImmutableArray<byte> AuthToken
	) : LogInResult;
	
	[MessagePackObject]
	public sealed record Failure : LogInResult;
}
