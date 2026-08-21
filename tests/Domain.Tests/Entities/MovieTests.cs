using Domain.Entities;
using Domain.Enums;

namespace Domain.Tests.Entities;

public class MovieTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesMovieWithNonEmptyIdAndInformedValues()
    {
        var movie = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);

        Assert.NotEqual(Guid.Empty, movie.Id);
        Assert.Equal("Gladiator", movie.Title);
        Assert.Equal("A Roman general seeks revenge.", movie.Synopsis);
        Assert.Equal(2000, movie.ReleaseYear);
        Assert.Equal(155, movie.DurationInMinutes);
        Assert.Equal(MovieGenre.Drama, movie.Genre);
    }
}
