using Application.Interfaces;
using Domain.Entities;
using Infra.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace Integration.Tests;

/// <summary>
/// Replaces the PostgreSQL-backed <see cref="AppDbContext"/> registration with one pointing at a
/// uniquely named EF Core in-memory database, so the integration suite runs with no external database.
/// </summary>
public class MovieCatalogWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Removes every service EF Core registered for AppDbContext, including the internal
            // IDbContextOptionsConfiguration<AppDbContext> entries AddDbContext accumulates: leaving
            // those behind would make the in-memory provider configured below coexist with the
            // PostgreSQL one already registered by AddInfraData, which EF Core rejects at runtime.
            var appDbContextDescriptors = services
                .Where(descriptor => descriptor.ServiceType.IsGenericType
                    && descriptor.ServiceType.GetGenericArguments() is [var genericArgument]
                    && genericArgument == typeof(AppDbContext))
                .ToList();

            foreach (var descriptor in appDbContextDescriptors)
            {
                services.Remove(descriptor);
            }

            services.RemoveAll<AppDbContext>();
            services.RemoveAll<IAppDbContext>();

            services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(_databaseName));
            services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        dbContext.Database.EnsureCreated();

        return host;
    }

    /// <summary>
    /// Seeds the in-memory database with the given movies.
    /// </summary>
    /// <param name="movies">The movies to persist before a test runs.</param>
    public void Seed(params Movie[] movies)
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        dbContext.Movies.AddRange(movies);
        dbContext.SaveChanges();
    }
}
