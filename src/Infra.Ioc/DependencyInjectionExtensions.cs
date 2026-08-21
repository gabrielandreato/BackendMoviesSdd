using Application.Interfaces;
using FluentValidation;
using Infra.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infra.Ioc;

/// <summary>
/// Extension methods that register the infrastructure and application dependencies, and that apply
/// database migrations at startup.
/// </summary>
public static class DependencyInjectionExtensions
{
    /// <summary>
    /// Registers the persistence dependencies: the EF Core <see cref="AppDbContext"/> and its binding
    /// to <see cref="IAppDbContext"/>.
    /// </summary>
    /// <param name="services">The service collection to register the dependencies into.</param>
    /// <param name="configuration">The application configuration, used to read the connection string.</param>
    public static IServiceCollection AddInfraData(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

        return services;
    }

    /// <summary>
    /// Registers the application dependencies: every FluentValidation validator declared in the
    /// <c>Application</c> assembly.
    /// </summary>
    /// <param name="services">The service collection to register the dependencies into.</param>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(IAppDbContext).Assembly);

        return services;
    }

    /// <summary>
    /// Applies every pending EF Core migration to the database, using a dedicated service scope.
    /// </summary>
    /// <param name="host">The host whose service provider resolves the <see cref="AppDbContext"/>.</param>
    public static IHost ApplyMigrations(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        dbContext.Database.Migrate();

        return host;
    }
}
