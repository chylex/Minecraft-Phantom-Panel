using System.Collections.Immutable;

namespace Phantom.Utils.Collections;

public static class CollectionExtensions {
	extension<TItem>(ICollection<TItem> collection) {
		public void AddRange(IEnumerable<TItem> items) {
			foreach (TItem item in items) {
				collection.Add(item);
			}
		}
		
		public void ReplaceContents(IEnumerable<TItem> items) {
			collection.Clear();
			collection.AddRange(items);
		}
	}
	
	extension(ImmutableDictionary) {
		public static ImmutableDictionary<TKey, TValue> From<TKey, TValue>(ReadOnlySpan<(TKey, TValue)> pairs) where TKey : notnull {
			var builder = ImmutableDictionary.CreateBuilder<TKey, TValue>();
			
			foreach ((TKey key, TValue value) in pairs) {
				builder.Add(key, value);
			}
			
			return builder.ToImmutable();
		}
	}
}
