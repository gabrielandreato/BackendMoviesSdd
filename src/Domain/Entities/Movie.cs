using Domain.Enums;

namespace Domain.Entities;

/// <summary>
/// A movie in the catalog.
/// </summary>
public class Movie
{
    public Guid Id { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Synopsis { get; private set; } = string.Empty;

    public int ReleaseYear { get; private set; }

    public int DurationInMinutes { get; private set; }

    public MovieGenre Genre { get; private set; }

    private Movie() { }

    public Movie(string title, string synopsis, int releaseYear, int durationInMinutes, MovieGenre genre)
    {
        Id = Guid.NewGuid();
        Title = title;
        Synopsis = synopsis;
        ReleaseYear = releaseYear;
        DurationInMinutes = durationInMinutes;
        Genre = genre;
    }

    /// <summary>
    /// Replaces every value of the movie, except its <see cref="Id"/>.
    /// </summary>
    public void Update(string title, string synopsis, int releaseYear, int durationInMinutes, MovieGenre genre)
    {
        Title = title;
        Synopsis = synopsis;
        ReleaseYear = releaseYear;
        DurationInMinutes = durationInMinutes;
        Genre = genre;
    }
}
