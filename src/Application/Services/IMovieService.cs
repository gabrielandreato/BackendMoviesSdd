using Application.Requests;
using Application.Responses;
using FluentResults;

namespace Application.Services;

/// <summary>
/// Orchestrates the movie catalog use cases.
/// </summary>
public interface IMovieService
{
    /// <summary>
    /// Searches the movie catalog, filtering by title and genre and returning the matches in pages.
    /// </summary>
    /// <param name="request">The filter and paging criteria.</param>
    /// <param name="cancellationToken">A token that observes cancellation requests.</param>
    Task<Result<PagedResult<MovieResponse>>> GetAsync(SearchMoviesRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves a movie by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the movie to retrieve.</param>
    /// <param name="cancellationToken">A token that observes cancellation requests.</param>
    Task<Result<MovieResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a new movie in the catalog.
    /// </summary>
    /// <param name="request">The data of the movie to create.</param>
    /// <param name="cancellationToken">A token that observes cancellation requests.</param>
    Task<Result<MovieResponse>> CreateAsync(CreateMovieRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces the data of an existing movie in the catalog.
    /// </summary>
    /// <param name="id">The identifier of the movie to update.</param>
    /// <param name="request">The new data of the movie.</param>
    /// <param name="cancellationToken">A token that observes cancellation requests.</param>
    Task<Result<MovieResponse>> UpdateAsync(Guid id, UpdateMovieRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Removes a movie from the catalog.
    /// </summary>
    /// <param name="id">The identifier of the movie to remove.</param>
    /// <param name="cancellationToken">A token that observes cancellation requests.</param>
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
