using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;

namespace Phantom.Web.Components.Forms.Base;

public abstract class FormInputBase<TValue> : ComponentBase {
	[CascadingParameter]
	private FormField<TValue> Field { get; set; } = null!;
	
	protected string Id => Field.Id;
	protected string Label => Field.Label;
	protected TValue? Value => Field.Value;
	protected EventCallback<TValue?> ValueChanged => Field.ValueChanged;
	protected Expression<Func<TValue?>>? ValueExpression => Field.ValueExpression;
	
	[Parameter(CaptureUnmatchedValues = true)]
	public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }
	
	protected Dictionary<string, object> GetAttributes() {
		var result = new Dictionary<string, object>();
		result.Add("id", Id);
		
		if (AdditionalAttributes != null) {
			foreach (var (key, value) in AdditionalAttributes) {
				result[key] = value;
			}
		}
		
		return result;
	}
}
