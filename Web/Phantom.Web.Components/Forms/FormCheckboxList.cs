using System.Collections;

namespace Phantom.Web.Components.Forms;

public sealed class FormCheckboxList<TItem> : IEnumerable<FormCheckboxList<TItem>.Checkbox> {
	public sealed class Checkbox(TItem item, bool @checked) {
		public TItem Item { get; } = item;
		public bool Checked { get; set; } = @checked;
	}
	
	private readonly List<Checkbox> checkboxes = [];
	
	public IEnumerable<TItem> CheckedItems => checkboxes.Where(static checkbox => checkbox.Checked).Select(static checkbox => checkbox.Item);
	
	public void SetItems(IEnumerable<TItem> items, Predicate<TItem> isChecked) {
		checkboxes.Clear();
		
		foreach (TItem item in items) {
			checkboxes.Add(new Checkbox(item, isChecked(item)));
		}
	}
	
	public IEnumerator<Checkbox> GetEnumerator() {
		return checkboxes.GetEnumerator();
	}
	
	IEnumerator IEnumerable.GetEnumerator() {
		return GetEnumerator();
	}
}
