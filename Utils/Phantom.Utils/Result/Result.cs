namespace Phantom.Utils.Result;

public union Result<TValue, TError>(Ok<TValue>, Err<TError>);
