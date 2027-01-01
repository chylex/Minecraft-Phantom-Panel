using System.Collections.Immutable;
using System.Text;
using MessagePack;

namespace Phantom.Common.Data.Agent.Instance;

[MessagePackObject]
[UnionTag<InstanceValues.Concatenation>(0)]
[UnionTag<InstanceValues.Text>(1)]
[UnionTag<InstanceValues.Path>(2)]
public interface IInstanceValue {
	string? Resolve(IInstanceValueResolver resolver);
}

public static class InstanceValues {
	[MessagePackObject]
	public sealed record Concatenation([property: Key(0)] ImmutableArray<IInstanceValue> Values) : IInstanceValue {
		public string? Resolve(IInstanceValueResolver resolver) {
			var result = new StringBuilder();
			
			foreach (IInstanceValue value in Values) {
				if (value.Resolve(resolver) is {} resolved) {
					result.Append(resolved);
				}
				else {
					return null;
				}
			}
			
			return result.ToString();
		}
		
		public override string ToString() {
			return "Concatenation[" + string.Join(",", Values) + "]";
		}
	}
	
	[MessagePackObject]
	public sealed record Text([property: Key(0)] string Value) : IInstanceValue {
		public string Resolve(IInstanceValueResolver resolver) {
			return Value;
		}
		
		public override string ToString() {
			return "Text[" + Value + "]";
		}
	}
	
	[MessagePackObject]
	public sealed record Path([property: Key(0)] IInstancePath Value) : IInstanceValue {
		public string? Resolve(IInstanceValueResolver resolver) {
			return resolver.Path(Value);
		}
		
		public override string ToString() {
			return "Path[" + Value + "]";
		}
	}
}
