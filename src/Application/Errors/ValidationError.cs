using FluentResults;
using FluentValidation.Results;

namespace Application.Errors;

/// <summary>
/// Error returned when a request fails validation, carrying every failure reported by its validator.
/// </summary>
public class ValidationError : Error
{
    public ValidationError(IEnumerable<ValidationFailure> failures)
        : base("One or more validation failures occurred.")
    {
        Failures = failures.ToList();

        foreach (var failure in Failures)
        {
            Reasons.Add(new Error(failure.ErrorMessage).WithMetadata("PropertyName", failure.PropertyName));
        }
    }

    public IEnumerable<ValidationFailure> Failures { get; }
}
