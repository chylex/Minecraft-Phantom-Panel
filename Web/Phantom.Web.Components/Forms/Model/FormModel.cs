using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components.Forms;
using Phantom.Utils.Collections;
using Phantom.Web.Components.Utils;

namespace Phantom.Web.Components.Forms.Model;

public abstract class FormModel {
	public EditContext EditContext { get; }
	public FormButtonSubmit.SubmitModel SubmitModel { get; } = new ();
	
	private readonly Dictionary<FieldIdentifier, FormField> fields = new ();
	private readonly MultiDictionary<FieldIdentifier, FieldIdentifier> fieldDependencies = new ();
	
	protected FormModel() {
		EditContext = BootstrapEditContext.Create(this);
		FormValidation.Register(this);
	}
	
	protected FormField<TValue> Field<TValue>(Expression<Func<TValue>> accessor) {
		FieldIdentifier fieldIdentifier = FieldIdentifier.Create(accessor);
		
		if (fields.TryGetValue(fieldIdentifier, out var field)) {
			return (FormField<TValue>) field;
		}
		else {
			var typedField = new FormField<TValue>(this, accessor.Compile(), fieldIdentifier);
			fields.Add(fieldIdentifier, typedField);
			return typedField;
		}
	}
	
	internal bool TryGetField(FieldIdentifier fieldIdentifier, [NotNullWhen(true)] out FormField? field) {
		return fields.TryGetValue(fieldIdentifier, out field);
	}
	
	internal IReadOnlyCollection<FormField> GetFields() {
		return fields.Values;
	}
	
	internal void AddFieldDependency(FieldIdentifier dependentFieldIdentifier, FieldIdentifier dependencyFieldIdentifier) {
		fieldDependencies.Add(dependencyFieldIdentifier, dependentFieldIdentifier);
	}
	
	internal IReadOnlyCollection<FieldIdentifier> GetFieldDependencyIdentifiers(FieldIdentifier fieldIdentifier) {
		return fieldDependencies[fieldIdentifier];
	}
}
