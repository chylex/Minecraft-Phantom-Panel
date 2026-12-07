using System.Diagnostics;
using Microsoft.AspNetCore.Components.Forms;

[assembly: DebuggerDisplay("{FieldName}", Target = typeof(FieldIdentifier))]

namespace Phantom.Web.Components.Forms.Model;

public abstract class FormField {
	internal abstract void Validate(ValidationMessageStore validationMessages);
}

public sealed class FormField<TValue> : FormField {
	private readonly FormModel formModel;
	private readonly Func<TValue> getFieldValue;
	private readonly FieldIdentifier fieldIdentifier;
	private readonly List<Action<FormFieldValidator<TValue>>> validationActions = [];
	
	internal FormField(FormModel formModel, Func<TValue> getFieldValue, FieldIdentifier fieldIdentifier) {
		this.formModel = formModel;
		this.getFieldValue = getFieldValue;
		this.fieldIdentifier = fieldIdentifier;
	}
	
	public FormField<TValue> DependsOn(string fieldName) {
		formModel.AddFieldDependency(formModel.EditContext.Field(fieldName), fieldIdentifier);
		return this;
	}
	
	internal override void Validate(ValidationMessageStore validationMessages) {
		var value = getFieldValue();
		var validator = new FormFieldValidator<TValue>(validationMessages, fieldIdentifier, value);
		
		foreach (var action in validationActions) {
			action(validator);
		}
	}
	
	public FormField<TValue> ValidatedBy(Action<FormFieldValidator<TValue>> validationAction) {
		validationActions.Add(validationAction);
		return this;
	}
	
	public FormField<TValue> InvalidWhen(Predicate<TValue> isValueInvalid, string errorMessage) {
		return ValidatedBy(validator => {
			if (isValueInvalid(validator.Value)) {
				validator.Fail(errorMessage);
			}
		});
	}
	
	public FormField<TValue> NotNull(string errorMessage) {
		return InvalidWhen(static value => value is null, errorMessage);
	}
}

