using Api.Middlewares;
using Application.Requests;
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
    /// Searches the movie catalog, filtering by title and genre and returning the matches in pages.
    /// </summary>
    /// <param name="request">The filter and paging criteria.</param>
    /// <param name="cancellationToken">A token that observes cancellation requests.</param>
    /// <returns>A page of movies matching the criteria.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<MovieResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAsync([FromQuery] SearchMoviesRequest request, CancellationToken cancellationToken)
    {
        var result = await _movieService.GetAsync(request, cancellationToken);

        return new ObjectResult(result);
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

    /// <summary>
    /// Creates a new movie in the catalog.
    /// </summary>
    /// <param name="request">The data of the movie to create.</param>
    /// <param name="cancellationToken">A token that observes cancellation requests.</param>
    /// <returns>The created movie, with the address of the new resource.</returns>
    [HttpPost]
    [ResultStatus(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(MovieResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync([FromBody] CreateMovieRequest request, CancellationToken cancellationToken)
    {
        var result = await _movieService.CreateAsync(request, cancellationToken);

        if (result.IsSuccess)
        {
            Response.Headers.Location = $"api/movies/{result.Value.Id}";
        }

        return new ObjectResult(result);
    }

    /// <summary>
    /// Replaces the data of an existing movie in the catalog.
    /// </summary>
    /// <param name="id">The identifier of the movie to update.</param>
    /// <param name="request">The new data of the movie.</param>
    /// <param name="cancellationToken">A token that observes cancellation requests.</param>
    /// <returns>The updated movie.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(MovieResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] UpdateMovieRequest request, CancellationToken cancellationToken)
    {
        var result = await _movieService.UpdateAsync(id, request, cancellationToken);

        return new ObjectResult(result);
    }

    /// <summary>
    /// Removes a movie from the catalog.
    /// </summary>
    /// <param name="id">The identifier of the movie to remove.</param>
    /// <param name="cancellationToken">A token that observes cancellation requests.</param>
    /// <returns>No content, when the movie is removed.</returns>
    [HttpDelete("{id:guid}")]
    [ResultStatus(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _movieService.DeleteAsync(id, cancellationToken);

        return new ObjectResult(result);
    }
}
