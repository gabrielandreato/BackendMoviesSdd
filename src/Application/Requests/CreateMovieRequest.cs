using Domain.Enums;

namespace Application.Requests;

/// <summary>
/// The data needed to create a new movie in the catalog.
/// </summary>
public class CreateMovieRequest
{
    public string Title { get; init; } = string.Empty;

    public string Synopsis { get; init; } = string.Empty;

    public int ReleaseYear { get; init; }

    public int DurationInMinutes { get; init; }

    public MovieGenre Genre { get; init; }
}
