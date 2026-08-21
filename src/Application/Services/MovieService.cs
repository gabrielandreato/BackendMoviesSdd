using Application.Errors;
using Application.Interfaces;
using Application.Requests;
using Application.Responses;
using Domain.Entities;
using FluentResults;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

/// <summary>
/// Orchestrates the movie catalog use cases.
/// </summary>
public class MovieService : IMovieService
{
    private readonly IAppDbContext _dbContext;
    private readonly IValidator<CreateMovieRequest> _createMovieRequestValidator;
    private readonly IValidator<UpdateMovieRequest> _updateMovieRequestValidator;

    public MovieService(
        IAppDbContext dbContext,
        IValidator<CreateMovieRequest> createMovieRequestValidator,
        IValidator<UpdateMovieRequest> updateMovieRequestValidator)
    {
        _dbContext = dbContext;
        _createMovieRequestValidator = createMovieRequestValidator;
        _updateMovieRequestValidator = updateMovieRequestValidator;
    }

    /// <inheritdoc />
    public async Task<Result<PagedResult<MovieResponse>>> GetAsync(SearchMoviesRequest request, CancellationToken cancellationToken)
    {
        var query = _dbContext.Movies.AsNoTracking();

        var term = request.Title?.Trim().ToLower();
        if (!string.IsNullOrWhiteSpace(term))
        {
            query = query.Where(movie => movie.Title.ToLower().Contains(term));
        }

        if (request.Genre.HasValue)
        {
            query = query.Where(movie => movie.Genre == request.Genre.Value);
        }

        query = query
            .OrderBy(movie => movie.Title)
            .ThenBy(movie => movie.Id);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(movie => new MovieResponse
            {
                Id = movie.Id,
                Title = movie.Title,
                Synopsis = movie.Synopsis,
                ReleaseYear = movie.ReleaseYear,
                DurationInMinutes = movie.DurationInMinutes,
                Genre = movie.Genre,
            })
            .ToListAsync(cancellationToken);

        return Result.Ok(new PagedResult<MovieResponse>
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount,
        });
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

    /// <inheritdoc />
    public async Task<Result<MovieResponse>> CreateAsync(CreateMovieRequest request, CancellationToken cancellationToken)
    {
        var validationResult = await _createMovieRequestValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Fail(new ValidationError(validationResult.Errors));
        }

        var movie = new Movie(request.Title, request.Synopsis, request.ReleaseYear, request.DurationInMinutes, request.Genre);

        _dbContext.Movies.Add(movie);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Ok(new MovieResponse
        {
            Id = movie.Id,
            Title = movie.Title,
            Synopsis = movie.Synopsis,
            ReleaseYear = movie.ReleaseYear,
            DurationInMinutes = movie.DurationInMinutes,
            Genre = movie.Genre,
        });
    }

    /// <inheritdoc />
    public async Task<Result<MovieResponse>> UpdateAsync(Guid id, UpdateMovieRequest request, CancellationToken cancellationToken)
    {
        var validationResult = await _updateMovieRequestValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Fail(new ValidationError(validationResult.Errors));
        }

        var movie = await _dbContext.Movies
            .FirstOrDefaultAsync(movie => movie.Id == id, cancellationToken);

        if (movie is null)
        {
            return Result.Fail(new NotFoundError(id));
        }

        movie.Update(request.Title, request.Synopsis, request.ReleaseYear, request.DurationInMinutes, request.Genre);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Ok(new MovieResponse
        {
            Id = movie.Id,
            Title = movie.Title,
            Synopsis = movie.Synopsis,
            ReleaseYear = movie.ReleaseYear,
            DurationInMinutes = movie.DurationInMinutes,
            Genre = movie.Genre,
        });
    }

    /// <inheritdoc />
    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var movie = await _dbContext.Movies
            .FirstOrDefaultAsync(movie => movie.Id == id, cancellationToken);

        if (movie is null)
        {
            return Result.Fail(new NotFoundError(id));
        }

        _dbContext.Movies.Remove(movie);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
