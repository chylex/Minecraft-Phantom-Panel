using System.Globalization;

namespace Phantom.Utils.Text;

public static class StringComparers {
	public static StringComparer Natural { get; } = StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering | CompareOptions.IgnoreCase);
	
	extension(StringComparer comparer) {
		public IComparer<T> Using<T>(Func<T, string> getKey) {
			return Comparer<T>.Create((from1, from2) => comparer.Compare(getKey(from1), getKey(from2)));
		}
	}
}
