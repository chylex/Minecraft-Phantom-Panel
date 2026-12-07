using Microsoft.AspNetCore.Components.Forms;

namespace Phantom.Web.Components.Forms.Model;

public sealed class FormFieldValidator<TValue> {
	private readonly ValidationMessageStore validationMessages;
	private readonly FieldIdentifier fieldIdentifier;
	
	public TValue Value { get; }
	
	internal FormFieldValidator(ValidationMessageStore validationMessages, FieldIdentifier fieldIdentifier, TValue value) {
		this.validationMessages = validationMessages;
		this.fieldIdentifier = fieldIdentifier;
		this.Value = value;
	}
	
	public void Fail(string message) {
		validationMessages.Add(fieldIdentifier, message);
	}
}
