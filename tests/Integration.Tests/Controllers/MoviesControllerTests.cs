using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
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
}
