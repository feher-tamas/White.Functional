using System;
using Xunit;
using White.Functional;

namespace White.Functional.Tests;

public class ResultTests
{
    [Fact]
    public void DefaultResult_IsFailure_WithUninitializedError()
    {
        Result result = default;

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal(Error.Uninitialized, result.Error);
    }

    [Fact]
    public void Failure_WithNoneError_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Result.Failure(Error.None));
    }

    [Fact]
    public void ImplicitConversion_FromError_CreatesFailureResult()
    {
        var error = Error.Failure("Code", "Message");
        Result result = error;

        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }
}
