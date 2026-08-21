using Domain.Enums;

namespace Application.Responses;

/// <summary>
/// The single response shape used by every movie endpoint.
/// </summary>
public class MovieResponse
{
    public Guid Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Synopsis { get; init; } = string.Empty;

    public int ReleaseYear { get; init; }

    public int DurationInMinutes { get; init; }

    public MovieGenre Genre { get; init; }
}
