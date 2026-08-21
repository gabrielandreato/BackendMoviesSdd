using Application.Requests;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Validates the rules an <see cref="UpdateMovieRequest"/> must satisfy.
/// </summary>
public class UpdateMovieRequestValidator : AbstractValidator<UpdateMovieRequest>
{
    public UpdateMovieRequestValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(request => request.Synopsis)
            .NotEmpty()
            .MaximumLength(2000);

        RuleFor(request => request.ReleaseYear)
            .InclusiveBetween(1888, 2100);

        RuleFor(request => request.DurationInMinutes)
            .InclusiveBetween(1, 1000);

        RuleFor(request => request.Genre)
            .IsInEnum();
    }
}
