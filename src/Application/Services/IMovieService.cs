using Application.Responses;
using FluentResults;

namespace Application.Services;

/// <summary>
/// Orchestrates the movie catalog use cases.
/// </summary>
public interface IMovieService
{
    /// <summary>
    /// Retrieves a movie by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the movie to retrieve.</param>
    /// <param name="cancellationToken">A token that observes cancellation requests.</param>
    Task<Result<MovieResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
