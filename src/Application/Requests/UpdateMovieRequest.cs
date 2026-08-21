using Domain.Enums;

namespace Application.Requests;

/// <summary>
/// The data needed to replace the values of an existing movie in the catalog.
/// </summary>
public class UpdateMovieRequest
{
    public string Title { get; init; } = string.Empty;

    public string Synopsis { get; init; } = string.Empty;

    public int ReleaseYear { get; init; }

    public int DurationInMinutes { get; init; }

    public MovieGenre Genre { get; init; }
}
