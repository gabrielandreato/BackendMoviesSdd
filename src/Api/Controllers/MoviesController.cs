using Application.Responses;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>
/// Exposes the movie catalog endpoints.
/// </summary>
[ApiController]
[Route("api/movies")]
public class MoviesController : ControllerBase
{
    private readonly IMovieService _movieService;

    /// <summary>
    /// Initializes a new instance of the <see cref="MoviesController"/> class.
    /// </summary>
    /// <param name="movieService">The service that implements the movie catalog use cases.</param>
    public MoviesController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    /// <summary>
    /// Retrieves a movie by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the movie to retrieve.</param>
    /// <param name="cancellationToken">A token that observes cancellation requests.</param>
    /// <returns>The movie, when found.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(MovieResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _movieService.GetByIdAsync(id, cancellationToken);

        return new ObjectResult(result);
    }
}
