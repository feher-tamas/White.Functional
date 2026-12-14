using System;

namespace White.Functional;

public readonly struct Result<T> : IResult
{
    private readonly bool _isSuccess;
    private readonly T? _value;
    private readonly Error? _error;

    public bool IsSuccess => _isSuccess;
    public bool IsFailure => !_isSuccess;
    public Error Error => _isSuccess ? Error.None : (_error ?? Error.Uninitialized);
    public T Value => _isSuccess ? _value! : throw new InvalidOperationException($"Cannot access Value of a failed Result. Error: {Error.Code}");

    private Result(bool isSuccess, T? value, Error error)
    {
        if (isSuccess && error != Error.None)
            throw new ArgumentException("Successful result cannot have an error.", nameof(error));
        if (!isSuccess && (error is null || error == Error.None))
            throw new ArgumentException("Failed result must have an error.", nameof(error));

        _isSuccess = isSuccess;
        _value = value;
        _error = error;
    }

    public static Result<T> Success(T value) => new(true, value, Error.None);
    public static Result<T> Failure(Error error) => new(false, default, error);

    public static implicit operator Result<T>(T value) => Success(value);
    public static implicit operator Result<T>(Error error) => Failure(error);
}
