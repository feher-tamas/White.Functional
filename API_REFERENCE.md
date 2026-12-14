# White.Functional API Reference

This document contains the public API signatures and usage examples for the `White.Functional` library. Use this as context for AI assistants when working with this package.

## Public API Signatures

```csharp
namespace White.Functional;

public enum ErrorType { Failure = 0, Validation = 1, NotFound = 2, Conflict = 3, Unauthorized = 4, Forbidden = 5 }

public record Error(string Code, string Message, ErrorType Type = ErrorType.Failure)
{
    public static readonly Error None;
    public static readonly Error Uninitialized;
    public static Error Failure(string code, string message);
    public static Error Validation(string code, string message);
    public static Error NotFound(string code, string message);
    public static Error Conflict(string code, string message);
    public static Error Unauthorized(string code, string message);
    public static Error Forbidden(string code, string message);
}

public sealed record ValidationError(IReadOnlyList<Error> Errors) : Error;

public interface IResult
{
    bool IsSuccess { get; }
    bool IsFailure { get; }
    Error Error { get; }
}

public readonly struct Result : IResult
{
    public bool IsSuccess { get; }
    public bool IsFailure { get; }
    public Error Error { get; }
    public static Result Success();
    public static Result Failure(Error error);
    public static Result<T> Success<T>(T value);
    public static Result<T> Failure<T>(Error error);
    public static implicit operator Result(Error error);
}

public readonly struct Result<T> : IResult
{
    public bool IsSuccess { get; }
    public bool IsFailure { get; }
    public Error Error { get; }
    public T Value { get; }
    public static Result<T> Success(T value);
    public static Result<T> Failure(Error error);
    public static implicit operator Result<T>(T value);
    public static implicit operator Result<T>(Error error);
}

public static class ResultExtensions
{
    public static TOut Match<TOut>(this Result result, Func<TOut> onSuccess, Func<Error, TOut> onFailure);
    public static TOut Match<T, TOut>(this Result<T> result, Func<T, TOut> onSuccess, Func<Error, TOut> onFailure);
    public static Result Combine(params IResult[] results);
}
```

## Examples

### 1. Early Return Pattern

```csharp
public Result<User> GetUser(int id)
{
    if (id <= 0)
        return Error.Validation("User.InvalidId", "ID must be greater than zero.");

    var user = _repository.GetById(id);
    if (user is null)
        return Error.NotFound("User.NotFound", $"User with ID {id} was not found.");

    return user; // Implicit conversion to Result<User>
}
```

### 2. Combine and Match

```csharp
public string ProcessOrder(Order order)
{
    var validationResult = ResultExtensions.Combine(
        ValidateStock(order),
        ValidatePayment(order),
        ValidateAddress(order)
    );

    return validationResult.Match(
        onSuccess: () => "Order processed successfully.",
        onFailure: error => error is ValidationError ve 
            ? $"Validation failed with {ve.Errors.Count} errors." 
            : $"Processing failed: {error.Message}"
    );
}
```
