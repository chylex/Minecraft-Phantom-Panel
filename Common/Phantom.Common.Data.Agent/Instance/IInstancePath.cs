using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Data.Agent.Instance;

[MessagePackObject]
[UnionTag<InstancePath.Global>(0)]
[UnionTag<InstancePath.Local>(1)]
[UnionTag<InstancePath.Runtime>(2)]
public interface IInstancePath {
	string? Resolve(IInstancePathResolver resolver);
}

public static class InstancePath {
	[MessagePackObject]
	public sealed record Global(
		[property: Key(0)] ImmutableArray<string> Segments
	) : IInstancePath {
		public string? Resolve(IInstancePathResolver resolver) {
			return resolver.Global(Segments);
		}
		
		public override string ToString() {
			return "Global[" + string.Join(separator: '/', Segments) + "]";
		}
	}
	
	[MessagePackObject]
	public sealed record Local(
		[property: Key(0)] ImmutableArray<string> Segments
	) : IInstancePath {
		public string? Resolve(IInstancePathResolver resolver) {
			return resolver.Local(Segments);
		}
		
		public override string ToString() {
			return "Local[" + string.Join(separator: '/', Segments) + "]";
		}
	}
	
	[MessagePackObject]
	public sealed record Runtime(
		[property: Key(0)] Guid Guid
	) : IInstancePath {
		public string? Resolve(IInstancePathResolver resolver) {
			return resolver.Runtime(Guid);
		}
		
		public override string ToString() {
			return "Runtime[" + Guid + "]";
		}
	}
}
