using System.Diagnostics.CodeAnalysis;
using MessagePack;
using Phantom.Utils.Result;

namespace Phantom.Common.Data;

[MessagePackObject(AllowPrivate = true)]
public sealed partial class Result<TValue, TError> {
	[Key(0)]
	private readonly bool hasValue;
	
	[Key(1)]
	private readonly TValue? value;
	
	[Key(2)]
	private readonly TError? error;
	
	[IgnoreMember]
	public TValue Value => hasValue ? value! : throw new InvalidOperationException("Attempted to get value from an error result.");
	
	[IgnoreMember]
	public TError Error => !hasValue ? error! : throw new InvalidOperationException("Attempted to get error from a success result.");
	
	private Result(bool hasValue, TValue? value, TError? error) {
		this.hasValue = hasValue;
		this.value = value;
		this.error = error;
	}
	
	public bool Is(TValue expectedValue) {
		return hasValue && EqualityComparer<TValue>.Default.Equals(value, expectedValue);
	}
	
	[return: NotNullIfNotNull(nameof(valueIfError))]
	public TValue? OrElse(TValue? valueIfError) {
		return hasValue ? Value : valueIfError;
	}
	
	public TOutput Into<TOutput>(Func<TValue, TOutput> valueConverter, Func<TError, TOutput> errorConverter) {
		return hasValue ? valueConverter(value!) : errorConverter(error!);
	}
	
	public Result<TValue, TNewError> MapError<TNewError>(Func<TError, TNewError> errorConverter) {
		return hasValue ? value! : errorConverter(error!);
	}
	
	public Utils.Result.Result<TValue, TError> Variant() {
		return hasValue ? new Ok<TValue>(Value) : new Err<TError>(Error);
	}
	
	public static implicit operator Result<TValue, TError>(TValue value) {
		return new Result<TValue, TError>(hasValue: true, value, error: default);
	}
	
	public static implicit operator Result<TValue, TError>(TError error) {
		return new Result<TValue, TError>(hasValue: false, value: default, error);
	}
	
	public static implicit operator bool(Result<TValue, TError> result) {
		return result.hasValue;
	}
}

[MessagePackObject(AllowPrivate = true)]
public sealed partial class Result<TError> {
	[Key(0)]
	private readonly bool hasValue;
	
	[Key(1)]
	private readonly TError? error;
	
	[IgnoreMember]
	public TError Error => !hasValue ? error! : throw new InvalidOperationException("Attempted to get error from a success result.");
	
	private Result(bool hasValue, TError? error) {
		this.hasValue = hasValue;
		this.error = error;
	}
	
	public bool TryGetError([MaybeNullWhen(false)] out TError error) {
		if (hasValue) {
			error = default;
			return false;
		}
		else {
			error = this.error!;
			return true;
		}
	}
	
	public static implicit operator Result<TError>([SuppressMessage("ReSharper", "UnusedParameter.Global")] Result.OkType _) {
		return new Result<TError>(hasValue: true, error: default);
	}
	
	public static implicit operator Result<TError>(TError error) {
		return new Result<TError>(hasValue: false, error);
	}
	
	public static implicit operator bool(Result<TError> result) {
		return result.hasValue;
	}
}

public static class Result {
	public static OkType Ok { get; }  = new ();
	
	public readonly record struct OkType;
}
