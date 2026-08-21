using Application.Interfaces;
using Application.Services;
using FluentValidation;
using Infra.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infra.Ioc;

/// <summary>
/// Extension methods that register the infrastructure and application dependencies.
/// </summary>
public static class DependencyInjectionExtensions
{
    /// <summary>
    /// Registers the persistence dependencies: the EF Core <see cref="AppDbContext"/>, its binding
    /// to <see cref="IAppDbContext"/>, and the hosted service that applies pending migrations at startup.
    /// </summary>
    /// <param name="services">The service collection to register the dependencies into.</param>
    /// <param name="configuration">The application configuration, used to read the connection string.</param>
    public static IServiceCollection AddInfraData(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

        services.AddHostedService<MigrationHostedService>();

        return services;
    }

    /// <summary>
    /// Registers the application dependencies: every FluentValidation validator declared in the
    /// <c>Application</c> assembly, and the application services.
    /// </summary>
    /// <param name="services">The service collection to register the dependencies into.</param>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(IAppDbContext).Assembly);

        services.AddScoped<IMovieService, MovieService>();

        return services;
    }
}
