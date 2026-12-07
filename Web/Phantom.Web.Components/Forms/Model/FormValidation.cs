using Microsoft.AspNetCore.Components.Forms;

namespace Phantom.Web.Components.Forms.Model;

sealed class FormValidation {
	public static void Register(FormModel formModel) {
		_ = new FormValidation(formModel);
	}
	
	private readonly FormModel formModel;
	private readonly ValidationMessageStore validationMessages;
	
	private FormValidation(FormModel formModel) {
		this.formModel = formModel;
		this.validationMessages = new ValidationMessageStore(formModel.EditContext);
		
		formModel.EditContext.OnFieldChanged += EditContextOnFieldChanged;
		formModel.EditContext.OnValidationRequested += EditContextOnOnValidationRequested;
	}
	
	private HashSet<FieldIdentifier>? alreadyNotifiedFields = null;
	
	private void EditContextOnFieldChanged(object? sender, FieldChangedEventArgs e) {
		var fieldIdentifier = e.FieldIdentifier;
		validationMessages.Clear(fieldIdentifier);
		
		if (formModel.TryGetField(fieldIdentifier, out var field)) {
			ValidateField(field);
			
			bool isOutermostValidation = false;
			
			if (alreadyNotifiedFields == null) {
				isOutermostValidation = true;
				alreadyNotifiedFields = [fieldIdentifier];
			}
			
			foreach (var fieldDependency in formModel.GetFieldDependencyIdentifiers(fieldIdentifier)) {
				if (alreadyNotifiedFields.Add(fieldDependency)) {
					formModel.EditContext.NotifyFieldChanged(fieldDependency);
				}
			}
			
			if (isOutermostValidation) {
				alreadyNotifiedFields = null;
			}
		}
		
		formModel.EditContext.NotifyValidationStateChanged();
	}
	
	private void EditContextOnOnValidationRequested(object? sender, ValidationRequestedEventArgs e) {
		validationMessages.Clear();
		
		foreach (var validationActions in formModel.GetFields()) {
			ValidateField(validationActions);
		}
		
		formModel.EditContext.NotifyValidationStateChanged();
	}
	
	private void ValidateField(FormField field) {
		field.Validate(validationMessages);
	}
}
