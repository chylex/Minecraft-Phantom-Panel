using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Phantom.Web.Components.Forms.Base;
using Phantom.Web.Components.Utils;

namespace Phantom.Web.Components.Forms.Fields;

public sealed class InputFieldNumeric<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TValue, TBoundary> : InputBase<TValue>, ICustomFormField where TValue : struct, INumber<TValue> where TBoundary : struct, INumber<TBoundary> {
	[Parameter]
	public FormNumberInputType Type { get; set; }
	
	[Parameter, EditorRequired]
	public TBoundary Min { get; set; }
	
	[Parameter, EditorRequired]
	public TBoundary Max { get; set; }
	
	[Parameter]
	public TBoundary? SoftMax { get; set; }
	
	[Parameter]
	public EventCallback<ChangeEventArgs> OnChange { get; set; }
	
	[Parameter]
	public EventCallback<FocusEventArgs> OnBlur { get; set; }
	
	[Parameter]
	public string ParsingErrorMessage { get; set; } = "{0} is not valid.";
	
	public bool TwoWayValueBinding { get; set; } = true;
	
	public void SetStringValue(string? value) {
		CurrentValueAsString = value;
	}
	
	[SuppressMessage("ReSharper", "NotAccessedPositionalProperty.Local")]
	private sealed record Key(object? Type, TBoundary Min, TBoundary Max, object? Step);
	
	protected override void BuildRenderTree(RenderTreeBuilder builder) {
		var type = Type.GetHtmlInputType();
		var step = AdditionalAttributes?.GetValueOrDefault("step");
		
		builder.OpenElement(sequence: 0, "input");
		builder.SetKey(new Key(type, Min, Max, step));
		builder.AddMultipleAttributes(sequence: 1, AdditionalAttributes);
		builder.AddAttribute(sequence: 2, "type", type);
		
		if (!string.IsNullOrEmpty(CssClass)) {
			builder.AddAttribute(sequence: 3, "class", CssClass);
		}
		
		builder.AddAttribute(sequence: 4, "name", NameAttributeValue);
		
		if (TwoWayValueBinding) {
			builder.AddAttribute(sequence: 5, "value", BindConverter.FormatValue(CurrentValueAsString));
			builder.SetUpdatesAttributeName("value");
		}
		
		builder.AddAttribute(sequence: 6, "min", BlazorUtils.FormatValueAsString(Min));
		builder.AddAttribute(sequence: 7, "max", BlazorUtils.FormatValueAsString(Max));
		
		builder.AddAttribute(sequence: 8, "onchange", OnChange);
		builder.AddAttribute(sequence: 9, "oninput", OnChange);
		builder.AddAttribute(sequence: 10, "onblur", OnBlur);
		builder.AddAttribute(sequence: 11, "style", GetCssStyle());
		builder.CloseElement();
	}
	
	private string GetCssStyle() {
		string style = $"--value-ratio: {Ratio(double.CreateSaturating(Value))};";
		
		if (SoftMax is not null) {
			style += $"--soft-maximum-ratio: {Ratio(double.CreateSaturating(SoftMax.Value))};";
		}
		
		return style;
	}
	
	private string Ratio(double value) {
		double min = double.CreateSaturating(Min);
		double max = double.CreateSaturating(Max);
		double ratio = min > max ? 0.0 : (value - min) / (max - min);
		return ratio.ToString("F4", CultureInfo.InvariantCulture);
	}
	
	protected override bool TryParseValueFromString(string? value, out TValue result, [NotNullWhen(false)] out string? validationErrorMessage) {
		try {
			if (BindConverter.TryConvertTo(value, CultureInfo.InvariantCulture, out result)) {
				validationErrorMessage = null;
				return true;
			}
		} catch (Exception) {
			// Ignore.
		}
		
		validationErrorMessage = string.Format(CultureInfo.InvariantCulture, ParsingErrorMessage, DisplayName ?? FieldIdentifier.FieldName);
		result = default;
		return false;
	}
	
	protected override string? FormatValueAsString(TValue value) {
		return BlazorUtils.FormatValueAsString(value);
	}
}
