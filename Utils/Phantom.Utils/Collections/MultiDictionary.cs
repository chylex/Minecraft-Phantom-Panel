namespace Phantom.Utils.Collections;

public sealed class MultiDictionary<TKey, TValue> where TKey : notnull {
	private readonly Dictionary<TKey, List<TValue>> dictionary = new ();
	
	public IReadOnlyList<TValue> this[TKey key] => dictionary.TryGetValue(key, out var list) ? list : [];
	
	public void Add(TKey key, TValue value) {
		if (!dictionary.TryGetValue(key, out var list)) {
			dictionary.Add(key, list = []);
		}
		
		list.Add(value);
	}
}
