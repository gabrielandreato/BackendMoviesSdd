using Application.Errors;
using Application.Requests;
using Application.Services;
using Application.Tests.Helpers;
using Application.Validators;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Application.Tests.Services;

public class MovieServiceTests
{
    private static MovieService CreateService(Application.Interfaces.IAppDbContext dbContext)
    {
        return new MovieService(
            dbContext,
            new CreateMovieRequestValidator(),
            new UpdateMovieRequestValidator());
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingMovie_ReturnsResponseWithEveryField()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var movie = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        dbContext.Movies.Add(movie);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var service = CreateService(dbContext);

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
        var service = CreateService(dbContext);
        var unknownId = Guid.NewGuid();

        var result = await service.GetByIdAsync(unknownId, CancellationToken.None);

        Assert.True(result.IsFailed);
        var error = Assert.IsType<NotFoundError>(Assert.Single(result.Errors));
        Assert.Equal(unknownId, error.Id);
    }

    [Fact]
    public async Task GetAsync_WithPartialTitle_FindsMovieContainingIt()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var gladiator = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        var otherMovie = new Movie("The Notebook", "A love story.", 2004, 123, MovieGenre.Romance);
        dbContext.Movies.AddRange(gladiator, otherMovie);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var service = CreateService(dbContext);

        var result = await service.GetAsync(new SearchMoviesRequest { Title = "Glad" }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Value.Items);
        Assert.Equal(gladiator.Id, item.Id);
    }

    [Fact]
    public async Task GetAsync_WithDifferentLetterCase_StillFindsTheMovie()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var gladiator = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        dbContext.Movies.Add(gladiator);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var service = CreateService(dbContext);

        var result = await service.GetAsync(new SearchMoviesRequest { Title = "GLADIATOR" }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Value.Items);
        Assert.Equal(gladiator.Id, item.Id);
    }

    [Fact]
    public async Task GetAsync_WithTitleSurroundedByBlankSpace_TrimsBeforeFiltering()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var gladiator = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        dbContext.Movies.Add(gladiator);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var service = CreateService(dbContext);

        var result = await service.GetAsync(new SearchMoviesRequest { Title = "  Gladiator  " }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Value.Items);
        Assert.Equal(gladiator.Id, item.Id);
    }

    [Fact]
    public async Task GetAsync_WithGenre_ReturnsOnlyMoviesOfThatGenre()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var drama = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        var romance = new Movie("The Notebook", "A love story.", 2004, 123, MovieGenre.Romance);
        dbContext.Movies.AddRange(drama, romance);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var service = CreateService(dbContext);

        var result = await service.GetAsync(new SearchMoviesRequest { Genre = MovieGenre.Romance }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Value.Items);
        Assert.Equal(romance.Id, item.Id);
    }

    [Fact]
    public async Task GetAsync_WithTitleAndGenre_AppliesBothFilters()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var gladiatorDrama = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        var gladiatorComedySameTitleWord = new Movie("Gladiator Kids", "A comedic take.", 2010, 90, MovieGenre.Comedy);
        var romance = new Movie("The Notebook", "A love story.", 2004, 123, MovieGenre.Romance);
        dbContext.Movies.AddRange(gladiatorDrama, gladiatorComedySameTitleWord, romance);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var service = CreateService(dbContext);

        var result = await service.GetAsync(
            new SearchMoviesRequest { Title = "Gladiator", Genre = MovieGenre.Drama },
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Value.Items);
        Assert.Equal(gladiatorDrama.Id, item.Id);
    }

    [Fact]
    public async Task GetAsync_WithNoMatch_ReturnsSuccessWithEmptyItemsAndZeroTotalCount()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var gladiator = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        dbContext.Movies.Add(gladiator);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var service = CreateService(dbContext);

        var result = await service.GetAsync(new SearchMoviesRequest { Title = "Unknown Movie" }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.Items);
        Assert.Equal(0, result.Value.TotalCount);
    }

    [Fact]
    public async Task GetAsync_WithNoCriterionInformed_ReturnsWholeCatalogPaged()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var gladiator = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        var romance = new Movie("The Notebook", "A love story.", 2004, 123, MovieGenre.Romance);
        dbContext.Movies.AddRange(gladiator, romance);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var service = CreateService(dbContext);

        var result = await service.GetAsync(new SearchMoviesRequest(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.TotalCount);
        Assert.Equal(2, result.Value.Items.Count());
    }

    [Fact]
    public async Task GetAsync_WithMoreMatchesThanPageSize_ReturnsOnePageAndFullTotalCount()
    {
        using var dbContext = TestApplicationDbContext.Create();
        for (var i = 0; i < 5; i++)
        {
            dbContext.Movies.Add(new Movie($"Movie {i}", "Synopsis.", 2000, 100, MovieGenre.Drama));
        }
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var service = CreateService(dbContext);

        var result = await service.GetAsync(new SearchMoviesRequest { Page = 1, PageSize = 2 }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Items.Count());
        Assert.Equal(5, result.Value.TotalCount);
        Assert.Equal(3, result.Value.TotalPages);
    }

    [Fact]
    public async Task GetAsync_ForSecondPage_ReturnsSliceWithNoOverlapWithFirstPage()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var movies = new List<Movie>();
        for (var i = 0; i < 5; i++)
        {
            movies.Add(new Movie($"Movie {i}", "Synopsis.", 2000, 100, MovieGenre.Drama));
        }
        dbContext.Movies.AddRange(movies);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var service = CreateService(dbContext);

        var firstPage = await service.GetAsync(new SearchMoviesRequest { Page = 1, PageSize = 2 }, CancellationToken.None);
        var secondPage = await service.GetAsync(new SearchMoviesRequest { Page = 2, PageSize = 2 }, CancellationToken.None);

        Assert.True(firstPage.IsSuccess);
        Assert.True(secondPage.IsSuccess);
        Assert.Equal(2, secondPage.Value.Items.Count());
        var expectedSlice = movies
            .OrderBy(movie => movie.Title)
            .ThenBy(movie => movie.Id)
            .Skip(2)
            .Take(2)
            .Select(movie => movie.Id)
            .ToList();
        Assert.Equal(expectedSlice, secondPage.Value.Items.Select(item => item.Id).ToList());
        var firstPageIds = firstPage.Value.Items.Select(item => item.Id).ToList();
        var secondPageIds = secondPage.Value.Items.Select(item => item.Id).ToList();
        Assert.Empty(firstPageIds.Intersect(secondPageIds));
    }

    [Fact]
    public async Task GetAsync_WithPageBeyondTheLast_ReturnsSuccessWithEmptyItemsAndRealTotalCount()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var gladiator = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        dbContext.Movies.Add(gladiator);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var service = CreateService(dbContext);

        var result = await service.GetAsync(new SearchMoviesRequest { Page = 5, PageSize = 10 }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.Items);
        Assert.Equal(1, result.Value.TotalCount);
    }

    [Fact]
    public async Task CreateAsync_WithValidData_SucceedsAndReturnsResponseWithGeneratedId()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var service = CreateService(dbContext);
        var request = new CreateMovieRequest
        {
            Title = "Gladiator",
            Synopsis = "A Roman general seeks revenge.",
            ReleaseYear = 2000,
            DurationInMinutes = 155,
            Genre = MovieGenre.Drama,
        };

        var result = await service.CreateAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value.Id);
        Assert.Equal(request.Title, result.Value.Title);
        Assert.Equal(request.Synopsis, result.Value.Synopsis);
        Assert.Equal(request.ReleaseYear, result.Value.ReleaseYear);
        Assert.Equal(request.DurationInMinutes, result.Value.DurationInMinutes);
        Assert.Equal(request.Genre, result.Value.Genre);
    }

    [Fact]
    public async Task CreateAsync_WithValidData_PersistsTheMovie()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var service = CreateService(dbContext);
        var request = new CreateMovieRequest
        {
            Title = "Gladiator",
            Synopsis = "A Roman general seeks revenge.",
            ReleaseYear = 2000,
            DurationInMinutes = 155,
            Genre = MovieGenre.Drama,
        };

        var result = await service.CreateAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var persisted = await dbContext.Movies.AsNoTracking().SingleOrDefaultAsync(movie => movie.Id == result.Value.Id);
        Assert.NotNull(persisted);
        Assert.Equal(request.Title, persisted!.Title);
        Assert.Equal(request.Synopsis, persisted.Synopsis);
        Assert.Equal(request.ReleaseYear, persisted.ReleaseYear);
        Assert.Equal(request.DurationInMinutes, persisted.DurationInMinutes);
        Assert.Equal(request.Genre, persisted.Genre);
    }

    [Fact]
    public async Task CreateAsync_WithValidData_IsFoundByALaterSearch()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var service = CreateService(dbContext);
        var uniqueTitle = $"Created Movie {Guid.NewGuid()}";
        var request = new CreateMovieRequest
        {
            Title = uniqueTitle,
            Synopsis = "A movie created through the service.",
            ReleaseYear = 2020,
            DurationInMinutes = 100,
            Genre = MovieGenre.Comedy,
        };

        var createResult = await service.CreateAsync(request, CancellationToken.None);
        Assert.True(createResult.IsSuccess);

        var searchResult = await service.GetAsync(new SearchMoviesRequest { Title = uniqueTitle }, CancellationToken.None);

        Assert.True(searchResult.IsSuccess);
        var found = Assert.Single(searchResult.Value.Items);
        Assert.Equal(createResult.Value.Id, found.Id);
    }

    [Fact]
    public async Task CreateAsync_WithMissingTitle_FailsWithValidationErrorAndCreatesNothing()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var service = CreateService(dbContext);
        var request = new CreateMovieRequest
        {
            Title = string.Empty,
            Synopsis = "A movie without a title.",
            ReleaseYear = 2020,
            DurationInMinutes = 100,
            Genre = MovieGenre.Comedy,
        };

        var result = await service.CreateAsync(request, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ValidationError>(Assert.Single(result.Errors));
        Assert.Empty(dbContext.Movies);
    }

    [Fact]
    public async Task UpdateAsync_WithExistingMovie_SucceedsAndReturnsResponseWithNewValues()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var movie = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        dbContext.Movies.Add(movie);
        await dbContext.SaveChangesAsync(CancellationToken.None);
        var service = CreateService(dbContext);
        var request = new UpdateMovieRequest
        {
            Title = "The Notebook",
            Synopsis = "A love story.",
            ReleaseYear = 2004,
            DurationInMinutes = 123,
            Genre = MovieGenre.Romance,
        };

        var result = await service.UpdateAsync(movie.Id, request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(movie.Id, result.Value.Id);
        Assert.Equal(request.Title, result.Value.Title);
        Assert.Equal(request.Synopsis, result.Value.Synopsis);
        Assert.Equal(request.ReleaseYear, result.Value.ReleaseYear);
        Assert.Equal(request.DurationInMinutes, result.Value.DurationInMinutes);
        Assert.Equal(request.Genre, result.Value.Genre);
    }

    [Fact]
    public async Task UpdateAsync_WithExistingMovie_PersistsTheNewValues()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var movie = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        dbContext.Movies.Add(movie);
        await dbContext.SaveChangesAsync(CancellationToken.None);
        var service = CreateService(dbContext);
        var request = new UpdateMovieRequest
        {
            Title = "The Notebook",
            Synopsis = "A love story.",
            ReleaseYear = 2004,
            DurationInMinutes = 123,
            Genre = MovieGenre.Romance,
        };

        var result = await service.UpdateAsync(movie.Id, request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var persisted = await dbContext.Movies.AsNoTracking().SingleOrDefaultAsync(m => m.Id == movie.Id);
        Assert.NotNull(persisted);
        Assert.Equal(movie.Id, persisted!.Id);
        Assert.Equal(request.Title, persisted.Title);
        Assert.Equal(request.Synopsis, persisted.Synopsis);
        Assert.Equal(request.ReleaseYear, persisted.ReleaseYear);
        Assert.Equal(request.DurationInMinutes, persisted.DurationInMinutes);
        Assert.Equal(request.Genre, persisted.Genre);
    }

    [Fact]
    public async Task UpdateAsync_WithUnknownIdentifier_FailsWithNotFoundErrorAndWritesNothing()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var service = CreateService(dbContext);
        var unknownId = Guid.NewGuid();
        var request = new UpdateMovieRequest
        {
            Title = "The Notebook",
            Synopsis = "A love story.",
            ReleaseYear = 2004,
            DurationInMinutes = 123,
            Genre = MovieGenre.Romance,
        };

        var result = await service.UpdateAsync(unknownId, request, CancellationToken.None);

        Assert.True(result.IsFailed);
        var error = Assert.IsType<NotFoundError>(Assert.Single(result.Errors));
        Assert.Equal(unknownId, error.Id);
        Assert.Empty(dbContext.Movies);
    }

    [Fact]
    public async Task UpdateAsync_WithInvalidData_FailsWithValidationErrorAndDoesNotChangeTheMovie()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var movie = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        dbContext.Movies.Add(movie);
        await dbContext.SaveChangesAsync(CancellationToken.None);
        var service = CreateService(dbContext);
        var request = new UpdateMovieRequest
        {
            Title = string.Empty,
            Synopsis = "A love story.",
            ReleaseYear = 2004,
            DurationInMinutes = 123,
            Genre = MovieGenre.Romance,
        };

        var result = await service.UpdateAsync(movie.Id, request, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ValidationError>(Assert.Single(result.Errors));
        var persisted = await dbContext.Movies.AsNoTracking().SingleOrDefaultAsync(m => m.Id == movie.Id);
        Assert.NotNull(persisted);
        Assert.Equal(movie.Title, persisted!.Title);
        Assert.Equal(movie.Synopsis, persisted.Synopsis);
        Assert.Equal(movie.ReleaseYear, persisted.ReleaseYear);
        Assert.Equal(movie.DurationInMinutes, persisted.DurationInMinutes);
        Assert.Equal(movie.Genre, persisted.Genre);
    }

    [Fact]
    public async Task DeleteAsync_WithExistingMovie_SucceedsAndTheMovieIsNoLongerFound()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var movie = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        dbContext.Movies.Add(movie);
        await dbContext.SaveChangesAsync(CancellationToken.None);
        var service = CreateService(dbContext);

        var result = await service.DeleteAsync(movie.Id, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var persisted = await dbContext.Movies.AsNoTracking().SingleOrDefaultAsync(m => m.Id == movie.Id);
        Assert.Null(persisted);
    }

    [Fact]
    public async Task DeleteAsync_WithUnknownIdentifier_FailsWithNotFoundErrorAndRemovesNothing()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var movie = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        dbContext.Movies.Add(movie);
        await dbContext.SaveChangesAsync(CancellationToken.None);
        var service = CreateService(dbContext);
        var unknownId = Guid.NewGuid();

        var result = await service.DeleteAsync(unknownId, CancellationToken.None);

        Assert.True(result.IsFailed);
        var error = Assert.IsType<NotFoundError>(Assert.Single(result.Errors));
        Assert.Equal(unknownId, error.Id);
        var persisted = await dbContext.Movies.AsNoTracking().SingleOrDefaultAsync(m => m.Id == movie.Id);
        Assert.NotNull(persisted);
    }

    [Fact]
    public async Task DeleteAsync_WithSeveralMovies_RemovesOnlyTheRequestedOne()
    {
        using var dbContext = TestApplicationDbContext.Create();
        var gladiator = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        var notebook = new Movie("The Notebook", "A love story.", 2004, 123, MovieGenre.Romance);
        var comedy = new Movie("Funny Movie", "A comedy.", 2010, 90, MovieGenre.Comedy);
        dbContext.Movies.AddRange(gladiator, notebook, comedy);
        await dbContext.SaveChangesAsync(CancellationToken.None);
        var service = CreateService(dbContext);

        var result = await service.DeleteAsync(notebook.Id, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var deleted = await dbContext.Movies.AsNoTracking().SingleOrDefaultAsync(m => m.Id == notebook.Id);
        Assert.Null(deleted);

        var searchResult = await service.GetAsync(new SearchMoviesRequest(), CancellationToken.None);
        Assert.True(searchResult.IsSuccess);
        Assert.Equal(2, searchResult.Value.TotalCount);
        Assert.Contains(searchResult.Value.Items, item => item.Id == gladiator.Id);
        Assert.Contains(searchResult.Value.Items, item => item.Id == comedy.Id);
    }
}
