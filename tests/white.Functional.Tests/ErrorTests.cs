using System;
using System.Collections.Generic;
using Xunit;
using White.Functional;

namespace White.Functional.Tests;

public class ErrorTests
{
    [Fact]
    public void Error_ValueEquality_WorksCorrectly()
    {
        var error1 = Error.Failure("Code1", "Message1");
        var error2 = Error.Failure("Code1", "Message1");
        var error3 = Error.Failure("Code2", "Message1");

        Assert.Equal(error1, error2);
        Assert.NotEqual(error1, error3);
        Assert.True(error1 == error2);
        Assert.False(error1 == error3);
    }

    [Fact]
    public void Error_StaticInstances_HaveCorrectValues()
    {
        Assert.Equal(string.Empty, Error.None.Code);
        Assert.Equal(string.Empty, Error.None.Message);
        Assert.Equal(ErrorType.Failure, Error.None.Type);

        Assert.Equal("Result.Uninitialized", Error.Uninitialized.Code);
        Assert.Equal("Result was not initialized.", Error.Uninitialized.Message);
        Assert.Equal(ErrorType.Failure, Error.Uninitialized.Type);
    }

    [Fact]
    public void Error_FactoryMethods_CreateCorrectTypes()
    {
        var failure = Error.Failure("F1", "Failure");
        Assert.Equal(ErrorType.Failure, failure.Type);

        var validation = Error.Validation("V1", "Validation");
        Assert.Equal(ErrorType.Validation, validation.Type);

        var notFound = Error.NotFound("N1", "NotFound");
        Assert.Equal(ErrorType.NotFound, notFound.Type);

        var conflict = Error.Conflict("C1", "Conflict");
        Assert.Equal(ErrorType.Conflict, conflict.Type);

        var unauthorized = Error.Unauthorized("U1", "Unauthorized");
        Assert.Equal(ErrorType.Unauthorized, unauthorized.Type);

        var forbidden = Error.Forbidden("F2", "Forbidden");
        Assert.Equal(ErrorType.Forbidden, forbidden.Type);
    }

    [Fact]
    public void ValidationError_Constructor_SetsPropertiesCorrectly()
    {
        var errors = new List<Error> { Error.Validation("V1", "Error 1") };
        var validationError = new ValidationError(errors);

        Assert.Equal("Validation.Multiple", validationError.Code);
        Assert.Equal("One or more validation errors occurred.", validationError.Message);
        Assert.Equal(ErrorType.Validation, validationError.Type);
        Assert.Same(errors, validationError.Errors);
    }

    [Fact]
    public void ValidationError_Constructor_ThrowsOnNull()
    {
        Assert.Throws<ArgumentNullException>(() => new ValidationError(null!));
    }
}
