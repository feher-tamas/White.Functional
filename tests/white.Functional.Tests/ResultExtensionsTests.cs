using System;
using Xunit;
using White.Functional;

namespace White.Functional.Tests;

public class ResultExtensionsTests
{
    [Fact]
    public void Match_Result_Success_CallsOnSuccess()
    {
        var result = Result.Success();
        var output = result.Match(() => "Success", error => "Failure");
        Assert.Equal("Success", output);
    }

    [Fact]
    public void Match_Result_Failure_CallsOnFailure()
    {
        var result = Result.Failure(Error.Failure("Code", "Message"));
        var output = result.Match(() => "Success", error => error.Code);
        Assert.Equal("Code", output);
    }

    [Fact]
    public void Match_ResultOfT_Success_CallsOnSuccess()
    {
        var result = Result<int>.Success(42);
        var output = result.Match(val => val.ToString(), error => "Failure");
        Assert.Equal("42", output);
    }

    [Fact]
    public void Match_ResultOfT_Failure_CallsOnFailure()
    {
        var result = Result<int>.Failure(Error.Failure("Code", "Message"));
        var output = result.Match(val => val.ToString(), error => error.Code);
        Assert.Equal("Code", output);
    }

    [Fact]
    public void Combine_ZeroErrors_ReturnsSuccess()
    {
        var result = ResultExtensions.Combine();
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Combine_OneError_ReturnsOriginalError()
    {
        var error = Error.Failure("Code", "Message");
        var result = ResultExtensions.Combine(Result.Success(), Result.Failure(error));
        
        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }

    [Fact]
    public void Combine_MultipleErrors_ReturnsValidationError()
    {
        var error1 = Error.Failure("Code1", "Message1");
        var error2 = Error.Failure("Code2", "Message2");
        var result = ResultExtensions.Combine(Result.Failure(error1), Result.Failure(error2));
        
        Assert.True(result.IsFailure);
        var validationError = Assert.IsType<ValidationError>(result.Error);
        Assert.Equal(2, validationError.Errors.Count);
        Assert.Equal(error1, validationError.Errors[0]);
        Assert.Equal(error2, validationError.Errors[1]);
    }

    [Fact]
    public void Combine_NestedValidationErrors_AreFlattened()
    {
        var error1 = Error.Failure("Code1", "Message1");
        var error2 = Error.Failure("Code2", "Message2");
        var validationError = new ValidationError(new[] { error1, error2 });
        var error3 = Error.Failure("Code3", "Message3");

        var result = ResultExtensions.Combine(Result.Failure(validationError), Result.Failure(error3));
        
        Assert.True(result.IsFailure);
        var combinedValidationError = Assert.IsType<ValidationError>(result.Error);
        Assert.Equal(3, combinedValidationError.Errors.Count);
        Assert.Equal(error1, combinedValidationError.Errors[0]);
        Assert.Equal(error2, combinedValidationError.Errors[1]);
        Assert.Equal(error3, combinedValidationError.Errors[2]);
    }

    [Fact]
    public void Combine_MixedTypes_WorksCorrectly()
    {
        IResult r1 = Result.Success();
        IResult r2 = Result<string>.Failure(Error.Failure("Code1", "Message1"));
        IResult r3 = Result<int>.Failure(Error.Failure("Code2", "Message2"));

        var result = ResultExtensions.Combine(r1, r2, r3);
        
        Assert.True(result.IsFailure);
        var validationError = Assert.IsType<ValidationError>(result.Error);
        Assert.Equal(2, validationError.Errors.Count);
    }
}
