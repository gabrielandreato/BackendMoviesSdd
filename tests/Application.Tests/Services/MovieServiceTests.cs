using Application.Errors;
using Application.Services;
using Application.Tests.Helpers;
using Domain.Entities;
using Domain.Enums;

namespace Application.Tests.Services;

public class MovieServiceTests
{
    [Fact]
    public async Task GetByIdAsync_WithExistingMovie_ReturnsResponseWithEveryField()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var movie = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        dbContext.Movies.Add(movie);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var service = new MovieService(dbContext);

        var result = await service.GetByIdAsync(movie.Id, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(movie.Id, result.Value.Id);
        Assert.Equal(movie.Title, result.Value.Title);
        Assert.Equal(movie.Synopsis, result.Value.Synopsis);
        Assert.Equal(movie.ReleaseYear, result.Value.ReleaseYear);
        Assert.Equal(movie.DurationInMinutes, result.Value.DurationInMinutes);
        Assert.Equal(movie.Genre, result.Value.Genre);
    }

    [Fact]
    public async Task GetByIdAsync_WithUnknownIdentifier_FailsWithNotFoundError()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var service = new MovieService(dbContext);
        var unknownId = Guid.NewGuid();

        var result = await service.GetByIdAsync(unknownId, CancellationToken.None);

        Assert.True(result.IsFailed);
        var error = Assert.IsType<NotFoundError>(Assert.Single(result.Errors));
        Assert.Equal(unknownId, error.Id);
    }
}
