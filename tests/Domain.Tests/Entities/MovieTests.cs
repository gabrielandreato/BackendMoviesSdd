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

    [Fact]
    public void Update_WithValidData_ReplacesEveryFieldAndKeepsTheSameId()
    {
        var movie = new Movie("Gladiator", "A Roman general seeks revenge.", 2000, 155, MovieGenre.Drama);
        var originalId = movie.Id;

        movie.Update("The Notebook", "A love story.", 2004, 123, MovieGenre.Romance);

        Assert.Equal(originalId, movie.Id);
        Assert.Equal("The Notebook", movie.Title);
        Assert.Equal("A love story.", movie.Synopsis);
        Assert.Equal(2004, movie.ReleaseYear);
        Assert.Equal(123, movie.DurationInMinutes);
        Assert.Equal(MovieGenre.Romance, movie.Genre);
    }
}
