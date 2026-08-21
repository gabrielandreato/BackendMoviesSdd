using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.Requests;

/// <summary>
/// The filter and paging criteria used to search the movie catalog.
/// </summary>
public class SearchMoviesRequest
{
    [MaxLength(200)]
    public string? Title { get; init; }

    [EnumDataType(typeof(MovieGenre))]
    public MovieGenre? Genre { get; init; }

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 50)]
    public int PageSize { get; init; } = 10;
}
