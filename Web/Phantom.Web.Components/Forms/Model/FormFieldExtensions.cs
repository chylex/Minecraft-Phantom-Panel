using System.Numerics;

namespace Phantom.Web.Components.Forms.Model;

public static class FormFieldExtensions {
	extension(FormField<string> field) {
		public FormField<string> NotBlank(string errorMessage) {
			return field.InvalidWhen(string.IsNullOrWhiteSpace, errorMessage);
		}
		
		public FormField<string> MaxLength(int maxLength, string errorMessage) {
			return field.InvalidWhen(value => value.Length > maxLength, errorMessage);
		}
	}
	
	extension<TValue>(FormField<TValue> field) where TValue : IComparisonOperators<TValue, TValue, bool> {
		public FormField<TValue> Between(TValue min, TValue max, string errorMessage) {
			return field.InvalidWhen(value => value < min || value > max, errorMessage);
		}
	}
}
