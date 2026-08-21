using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Requests;
using Application.Responses;
using Domain.Entities;
using Domain.Enums;

namespace Integration.Tests.Controllers;

public class MoviesControllerTests : IClassFixture<MovieCatalogWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly MovieCatalogWebApplicationFactory _factory;

    public MoviesControllerTests(MovieCatalogWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetById_WithExistingMovie_ReturnsOkWithFullMovieResponse()
    {
        var movie = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        _factory.Seed(movie);
        var client = _factory.CreateClient();

        var response = await client.GetAsync($"api/movies/{movie.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<MovieResponse>(JsonOptions);
        Assert.NotNull(body);
        Assert.Equal(movie.Id, body!.Id);
        Assert.Equal(movie.Title, body.Title);
        Assert.Equal(movie.Synopsis, body.Synopsis);
        Assert.Equal(movie.ReleaseYear, body.ReleaseYear);
        Assert.Equal(movie.DurationInMinutes, body.DurationInMinutes);
        Assert.Equal(movie.Genre, body.Genre);
    }

    [Fact]
    public async Task GetById_WithUnknownIdentifier_ReturnsNotFound()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync($"api/movies/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_WithSearchCriteria_ReturnsOkWithPagedEnvelope()
    {
        var uniqueTitle = $"Search Envelope Movie {Guid.NewGuid()}";
        var movie = new Movie(uniqueTitle, "A movie used to test the paging envelope.", 2001, 100, MovieGenre.Action);
        _factory.Seed(movie);
        var client = _factory.CreateClient();

        var response = await client.GetAsync($"api/movies?title={Uri.EscapeDataString(uniqueTitle)}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<PagedResult<MovieResponse>>(JsonOptions);
        Assert.NotNull(body);
        Assert.Single(body!.Items);
        Assert.Equal(movie.Id, body.Items.Single().Id);
        Assert.Equal(1, body.Page);
        Assert.Equal(10, body.PageSize);
        Assert.Equal(1, body.TotalCount);
        Assert.Equal(1, body.TotalPages);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var totalPagesProperty = document.RootElement.GetProperty("totalPages");
        Assert.Equal(1, totalPagesProperty.GetInt32());
    }

    [Fact]
    public async Task Get_WithOutOfRangePageSize_ReturnsBadRequest()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("api/movies?pageSize=1000");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_WithUnknownGenre_ReturnsBadRequest()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("api/movies?genre=NotAGenre");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_WithValidBody_ReturnsCreatedWithLocationHeaderAndBody()
    {
        var client = _factory.CreateClient();
        var uniqueTitle = $"Created Via Api {Guid.NewGuid()}";
        var request = new CreateMovieRequest
        {
            Title = uniqueTitle,
            Synopsis = "A movie created through the API.",
            ReleaseYear = 2020,
            DurationInMinutes = 100,
            Genre = MovieGenre.Comedy,
        };

        var response = await client.PostAsJsonAsync("api/movies", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var body = await response.Content.ReadFromJsonAsync<MovieResponse>(JsonOptions);
        Assert.NotNull(body);
        Assert.NotEqual(Guid.Empty, body!.Id);
        Assert.Equal(request.Title, body.Title);
        Assert.Equal(request.Synopsis, body.Synopsis);
        Assert.Equal(request.ReleaseYear, body.ReleaseYear);
        Assert.Equal(request.DurationInMinutes, body.DurationInMinutes);
        Assert.Equal(request.Genre, body.Genre);
        Assert.EndsWith($"api/movies/{body.Id}", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Post_WithBodyMissingTitle_ReturnsBadRequestAndCreatesNothing()
    {
        var client = _factory.CreateClient();
        var beforeResponse = await client.GetAsync("api/movies?pageSize=1");
        var beforeBody = await beforeResponse.Content.ReadFromJsonAsync<PagedResult<MovieResponse>>(JsonOptions);
        var totalCountBefore = beforeBody!.TotalCount;

        var request = new CreateMovieRequest
        {
            Title = string.Empty,
            Synopsis = "A movie without a title.",
            ReleaseYear = 2020,
            DurationInMinutes = 100,
            Genre = MovieGenre.Comedy,
        };

        var response = await client.PostAsJsonAsync("api/movies", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var afterResponse = await client.GetAsync("api/movies?pageSize=1");
        var afterBody = await afterResponse.Content.ReadFromJsonAsync<PagedResult<MovieResponse>>(JsonOptions);
        Assert.Equal(totalCountBefore, afterBody!.TotalCount);
    }

    [Fact]
    public async Task Put_WithValidBody_ReturnsOkWithUpdatedValues()
    {
        var movie = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        _factory.Seed(movie);
        var client = _factory.CreateClient();
        var request = new UpdateMovieRequest
        {
            Title = "The Notebook",
            Synopsis = "A love story.",
            ReleaseYear = 2004,
            DurationInMinutes = 123,
            Genre = MovieGenre.Romance,
        };

        var response = await client.PutAsJsonAsync($"api/movies/{movie.Id}", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<MovieResponse>(JsonOptions);
        Assert.NotNull(body);
        Assert.Equal(movie.Id, body!.Id);
        Assert.Equal(request.Title, body.Title);
        Assert.Equal(request.Synopsis, body.Synopsis);
        Assert.Equal(request.ReleaseYear, body.ReleaseYear);
        Assert.Equal(request.DurationInMinutes, body.DurationInMinutes);
        Assert.Equal(request.Genre, body.Genre);
    }

    [Fact]
    public async Task Put_WithInvalidBody_ReturnsBadRequestAndLeavesTheStoredMovieUnchanged()
    {
        var movie = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        _factory.Seed(movie);
        var client = _factory.CreateClient();
        var request = new UpdateMovieRequest
        {
            Title = string.Empty,
            Synopsis = "A love story.",
            ReleaseYear = 2004,
            DurationInMinutes = 123,
            Genre = MovieGenre.Romance,
        };

        var response = await client.PutAsJsonAsync($"api/movies/{movie.Id}", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var getResponse = await client.GetAsync($"api/movies/{movie.Id}");
        var body = await getResponse.Content.ReadFromJsonAsync<MovieResponse>(JsonOptions);
        Assert.NotNull(body);
        Assert.Equal(movie.Title, body!.Title);
        Assert.Equal(movie.Synopsis, body.Synopsis);
        Assert.Equal(movie.ReleaseYear, body.ReleaseYear);
        Assert.Equal(movie.DurationInMinutes, body.DurationInMinutes);
        Assert.Equal(movie.Genre, body.Genre);
    }

    [Fact]
    public async Task Put_WithUnknownIdentifier_ReturnsNotFound()
    {
        var client = _factory.CreateClient();
        var request = new UpdateMovieRequest
        {
            Title = "The Notebook",
            Synopsis = "A love story.",
            ReleaseYear = 2004,
            DurationInMinutes = 123,
            Genre = MovieGenre.Romance,
        };

        var response = await client.PutAsJsonAsync($"api/movies/{Guid.NewGuid()}", request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_WithExistingMovie_ReturnsNoContentWithNoBodyAndLaterGetReturnsNotFound()
    {
        var movie = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        _factory.Seed(movie);
        var client = _factory.CreateClient();

        var response = await client.DeleteAsync($"api/movies/{movie.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Empty(body);

        var getResponse = await client.GetAsync($"api/movies/{movie.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_WithUnknownIdentifier_ReturnsNotFound()
    {
        var client = _factory.CreateClient();

        var response = await client.DeleteAsync($"api/movies/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
