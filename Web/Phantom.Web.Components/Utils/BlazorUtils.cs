using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Components;

namespace Phantom.Web.Components.Utils;

static class BlazorUtils {
	[SuppressMessage("ReSharper", "MergeAndPattern")]
	public static bool CombineBooleansWithOr(IReadOnlyDictionary<string, object>? additionalAttributes, string attributeName, bool value) {
		return value || (additionalAttributes is not null && additionalAttributes.TryGetValue(attributeName, out var @bool) && @bool is bool and true);
	}
	
	public static string MergeClassNames(string classNames, IReadOnlyDictionary<string, object>? additionalAttributes) {
		if (additionalAttributes == null || !additionalAttributes.TryGetValue("class", out var additionalClassNames)) {
			return classNames;
		}
		else {
			return $"{classNames} {additionalClassNames}";
		}
	}
	
	public static void RequireEitherParameterIsSet<T1, T2>(
		T1 parameterValue1,
		T2 parameterValue2,
		[CallerArgumentExpression(nameof(parameterValue1))]
		string parameterName1 = "",
		[CallerArgumentExpression(nameof(parameterValue2))]
		string parameterName2 = ""
	) {
		if (parameterValue1 is null && parameterValue2 is null) {
			throw new InvalidOperationException($"Either {parameterName1} or {parameterName2} must be set.");
		}
		
		RequireNotBothParametersSet(parameterValue1, parameterValue2, parameterName1, parameterName2);
	}
	
	public static void RequireNotBothParametersSet<T1, T2>(
		T1 parameterValue1,
		T2 parameterValue2,
		[CallerArgumentExpression(nameof(parameterValue1))]
		string parameterName1 = "",
		[CallerArgumentExpression(nameof(parameterValue2))]
		string parameterName2 = ""
	) {
		if (parameterValue1 is not null && parameterValue2 is not null) {
			throw new InvalidOperationException($"Either {parameterName1} or {parameterName2} must be set, but not both.");
		}
	}
	
	public static string? FormatValueAsString<TValue>(TValue? value) where TValue : INumber<TValue> {
		return value switch {
			null      => null,
			int v     => BindConverter.FormatValue(v, CultureInfo.InvariantCulture),
			long v    => BindConverter.FormatValue(v, CultureInfo.InvariantCulture),
			short v   => BindConverter.FormatValue(v, CultureInfo.InvariantCulture),
			float v   => BindConverter.FormatValue(v, CultureInfo.InvariantCulture),
			double v  => BindConverter.FormatValue(v, CultureInfo.InvariantCulture),
			decimal v => BindConverter.FormatValue(v, CultureInfo.InvariantCulture),
			ushort v  => BindConverter.FormatValue((int) v, CultureInfo.InvariantCulture),
			uint v    => BindConverter.FormatValue((long) v, CultureInfo.InvariantCulture),
			_         => throw new InvalidOperationException($"Unsupported value type {value.GetType()}"),
		};
	}
}
