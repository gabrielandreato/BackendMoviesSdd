using Application.Requests;
using Application.Validators;
using Domain.Enums;

namespace Application.Tests.Validators;

public class UpdateMovieRequestValidatorTests
{
    private static UpdateMovieRequest CreateValidRequest()
    {
        return new UpdateMovieRequest
        {
            Title = "Gladiator",
            Synopsis = "A Roman general seeks revenge.",
            ReleaseYear = 2000,
            DurationInMinutes = 155,
            Genre = MovieGenre.Drama,
        };
    }

    [Fact]
    public void Validate_WithValidRequest_Passes()
    {
        var validator = new UpdateMovieRequestValidator();
        var request = CreateValidRequest();

        var result = validator.Validate(request);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_WithEmptyTitle_FailsNamingTitle()
    {
        var validator = new UpdateMovieRequestValidator();
        var request = new UpdateMovieRequest
        {
            Title = string.Empty,
            Synopsis = "A Roman general seeks revenge.",
            ReleaseYear = 2000,
            DurationInMinutes = 155,
            Genre = MovieGenre.Drama,
        };

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMovieRequest.Title));
    }

    [Fact]
    public void Validate_WithTitleOverTwoHundredCharacters_FailsNamingTitle()
    {
        var validator = new UpdateMovieRequestValidator();
        var request = new UpdateMovieRequest
        {
            Title = new string('a', 201),
            Synopsis = "A Roman general seeks revenge.",
            ReleaseYear = 2000,
            DurationInMinutes = 155,
            Genre = MovieGenre.Drama,
        };

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMovieRequest.Title));
    }

    [Fact]
    public void Validate_WithEmptySynopsis_FailsNamingSynopsis()
    {
        var validator = new UpdateMovieRequestValidator();
        var request = new UpdateMovieRequest
        {
            Title = "Gladiator",
            Synopsis = string.Empty,
            ReleaseYear = 2000,
            DurationInMinutes = 155,
            Genre = MovieGenre.Drama,
        };

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMovieRequest.Synopsis));
    }

    [Fact]
    public void Validate_WithSynopsisOverTwoThousandCharacters_FailsNamingSynopsis()
    {
        var validator = new UpdateMovieRequestValidator();
        var request = new UpdateMovieRequest
        {
            Title = "Gladiator",
            Synopsis = new string('a', 2001),
            ReleaseYear = 2000,
            DurationInMinutes = 155,
            Genre = MovieGenre.Drama,
        };

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMovieRequest.Synopsis));
    }

    [Theory]
    [InlineData(1887)]
    [InlineData(2101)]
    public void Validate_WithReleaseYearOutsideAllowedRange_FailsNamingReleaseYear(int releaseYear)
    {
        var validator = new UpdateMovieRequestValidator();
        var request = new UpdateMovieRequest
        {
            Title = "Gladiator",
            Synopsis = "A Roman general seeks revenge.",
            ReleaseYear = releaseYear,
            DurationInMinutes = 155,
            Genre = MovieGenre.Drama,
        };

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMovieRequest.ReleaseYear));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1001)]
    public void Validate_WithDurationOutsideAllowedRange_FailsNamingDuration(int durationInMinutes)
    {
        var validator = new UpdateMovieRequestValidator();
        var request = new UpdateMovieRequest
        {
            Title = "Gladiator",
            Synopsis = "A Roman general seeks revenge.",
            ReleaseYear = 2000,
            DurationInMinutes = durationInMinutes,
            Genre = MovieGenre.Drama,
        };

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMovieRequest.DurationInMinutes));
    }

    [Fact]
    public void Validate_WithGenreOutsideDefinedEnum_FailsNamingGenre()
    {
        var validator = new UpdateMovieRequestValidator();
        var request = new UpdateMovieRequest
        {
            Title = "Gladiator",
            Synopsis = "A Roman general seeks revenge.",
            ReleaseYear = 2000,
            DurationInMinutes = 155,
            Genre = (MovieGenre)999,
        };

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMovieRequest.Genre));
    }
}
