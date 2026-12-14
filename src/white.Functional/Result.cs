using System;

namespace White.Functional;

public readonly struct Result : IResult
{
    private readonly bool _isSuccess;
    private readonly Error? _error;

    public bool IsSuccess => _isSuccess;
    public bool IsFailure => !_isSuccess;
    public Error Error => _isSuccess ? Error.None : (_error ?? Error.Uninitialized);

    private Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
            throw new ArgumentException("Successful result cannot have an error.", nameof(error));
        if (!isSuccess && (error is null || error == Error.None))
            throw new ArgumentException("Failed result must have an error.", nameof(error));

        _isSuccess = isSuccess;
        _error = error;
    }

    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);
    public static Result<T> Success<T>(T value) => Result<T>.Success(value);
    public static Result<T> Failure<T>(Error error) => Result<T>.Failure(error);

    public static implicit operator Result(Error error) => Failure(error);
}
