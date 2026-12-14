using System;
using System.Collections.Generic;

namespace White.Functional;

public sealed record ValidationError : Error
{
    public IReadOnlyList<Error> Errors { get; }

    public ValidationError(IReadOnlyList<Error> errors) 
        : base("Validation.Multiple", "One or more validation errors occurred.", ErrorType.Validation)
    {
        ArgumentNullException.ThrowIfNull(errors);
        Errors = errors;
    }
}
