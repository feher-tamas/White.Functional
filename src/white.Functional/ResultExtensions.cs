using System;
using System.Collections.Generic;

namespace White.Functional;

public static class ResultExtensions
{
    public static TOut Match<TOut>(this Result result, Func<TOut> onSuccess, Func<Error, TOut> onFailure)
    {
        return result.IsSuccess ? onSuccess() : onFailure(result.Error);
    }

    public static TOut Match<T, TOut>(this Result<T> result, Func<T, TOut> onSuccess, Func<Error, TOut> onFailure)
    {
        return result.IsSuccess ? onSuccess(result.Value) : onFailure(result.Error);
    }

    public static Result Combine(params IResult[] results)
    {
        if (results is null || results.Length == 0)
            return Result.Success();

        var errors = new List<Error>();
        foreach (var result in results)
        {
            if (result.IsFailure)
            {
                if (result.Error is ValidationError validationError)
                {
                    errors.AddRange(validationError.Errors);
                }
                else
                {
                    errors.Add(result.Error);
                }
            }
        }

        if (errors.Count == 0)
            return Result.Success();
        
        if (errors.Count == 1)
            return Result.Failure(errors[0]);

        return Result.Failure(new ValidationError(errors));
    }
}
