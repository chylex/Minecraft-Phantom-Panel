using Microsoft.AspNetCore.Components.Forms;

namespace Phantom.Web.Components.Forms.Fields;

public sealed class InputSelectField<TValue> : InputSelect<TValue> {
	internal new FieldIdentifier FieldIdentifier => base.FieldIdentifier;
	
	internal void SetValue(TValue value) {
		CurrentValue = value;
	}
}
