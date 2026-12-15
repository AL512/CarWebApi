using CarWebApi.Database;
using CarWebApi.Repositories;
using CarWebApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CarWebApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<CarApiDbContext>((serviceProvider, options) =>
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var connectionStr = configuration.GetSection("DatabaseConfig")["PostgreSQLConnection"];
            options.UseNpgsql(connectionStr);
        });

        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();
        services.AddScoped<ICarRepository, CarRepository>();

        services.AddHealthChecks()
            .AddDbContextCheck<CarApiDbContext>(tags: ["ready"]);

        return services;
    }

    public static void ApplyDatabase(this IServiceProvider services, IConfiguration configuration)
    {
        if (!IsMigrationEnabled(configuration))
        {
            return;
        }

        var context = services.GetRequiredService<CarApiDbContext>();
        context.Database.Migrate();
        DbInitializer.Initialize(context);
    }

    private static bool IsMigrationEnabled(IConfiguration configuration)
    {
        var value = configuration["Database:ApplyMigrations"];
        return bool.TryParse(value, out var apply) && apply;
    }
}
