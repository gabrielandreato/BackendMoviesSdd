using Application.Errors;
using Application.Interfaces;
using Application.Responses;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

/// <summary>
/// Orchestrates the movie catalog use cases.
/// </summary>
public class MovieService : IMovieService
{
    private readonly IAppDbContext _dbContext;

    public MovieService(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public async Task<Result<MovieResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var movie = await _dbContext.Movies
            .AsNoTracking()
            .Where(movie => movie.Id == id)
            .Select(movie => new MovieResponse
            {
                Id = movie.Id,
                Title = movie.Title,
                Synopsis = movie.Synopsis,
                ReleaseYear = movie.ReleaseYear,
                DurationInMinutes = movie.DurationInMinutes,
                Genre = movie.Genre,
            })
            .FirstOrDefaultAsync(cancellationToken);

        return movie is null
            ? Result.Fail(new NotFoundError(id))
            : Result.Ok(movie);
    }
}
