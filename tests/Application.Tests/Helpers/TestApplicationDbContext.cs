using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Tests.Helpers;

/// <summary>
/// A real <see cref="DbContext"/> implementing <see cref="IAppDbContext"/> over the EF Core in-memory
/// provider, used as a fake database by the Application test suite.
/// </summary>
public class TestApplicationDbContext : DbContext, IAppDbContext
{
    public TestApplicationDbContext(DbContextOptions<TestApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();

    /// <summary>
    /// Creates a new instance backed by a uniquely named in-memory database.
    /// </summary>
    public static TestApplicationDbContext Create()
    {
        var options = new DbContextOptionsBuilder<TestApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new TestApplicationDbContext(options);
    }
}
