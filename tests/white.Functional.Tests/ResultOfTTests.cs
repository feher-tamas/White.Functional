using System;
using Xunit;
using White.Functional;

namespace White.Functional.Tests;

public class ResultOfTTests
{
    [Fact]
    public void DefaultResult_IsFailure_WithUninitializedError()
    {
        Result<int> result = default;

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal(Error.Uninitialized, result.Error);
    }

    [Fact]
    public void Failure_WithNoneError_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Result<int>.Failure(Error.None));
    }

    [Fact]
    public void Value_OnFailedResult_ThrowsInvalidOperationException()
    {
        var result = Result<int>.Failure(Error.Failure("Code", "Message"));

        var ex = Assert.Throws<InvalidOperationException>(() => result.Value);
        Assert.Contains("Code", ex.Message);
    }

    [Fact]
    public void ImplicitConversion_FromValue_CreatesSuccessResult()
    {
        Result<int> result = 42;

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void ImplicitConversion_FromError_CreatesFailureResult()
    {
        var error = Error.Failure("Code", "Message");
        Result<int> result = error;

        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }
}
