# White.Functional

A lightweight, zero-dependency, allocation-free Result pattern implementation for modern .NET applications.

## Features

- **Zero Dependencies:** Built entirely on the .NET 8 Base Class Library.
- **Allocation-Free:** `Result` and `Result<T>` are implemented as `readonly struct` to avoid heap allocations on the hot path.
- **Default Safety:** Uninitialized results (`default(Result)`) safely evaluate to a failure state with an `Error.Uninitialized` error, preventing accidental success states.
- **Simple & Explicit:** Avoids complex Railway-Oriented Programming (ROP) chains in favor of standard C# control flow (early returns).
- **Built-in Error Types:** Standardized error types (`Failure`, `Validation`, `NotFound`, `Conflict`, `Unauthorized`, `Forbidden`) and a dedicated `ValidationError` for aggregating multiple issues.

## Getting Started

Return `Result` or `Result<T>` from your methods instead of throwing exceptions for expected domain errors:

```csharp
using White.Functional;

public Result<int> Divide(int a, int b)
{
    if (b == 0)
    {
        return Error.Validation("Math.DivideByZero", "Cannot divide by zero.");
    }

    return a / b;
}
```

Use `Match` to handle the outcome:

```csharp
var result = Divide(10, 0);

var message = result.Match(
    onSuccess: value => $"The result is {value}",
    onFailure: error => $"Failed: {error.Message}"
);
```
