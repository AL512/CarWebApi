using CarWebApi.Database;
using CarWebApi.Models.Cars;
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

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();
        services.AddScoped<ICarRepository, CarRepository>();
        services.AddScoped<IGenericRepository<Car>>(provider => provider.GetRequiredService<ICarRepository>());
        services.AddScoped<IUnitOfWorkCarApi, UnitOfWork<CarApiDbContext>>();

        return services;
    }

    public static void ApplyDatabase(this IServiceProvider services)
    {
        var context = services.GetRequiredService<CarApiDbContext>();
        if (context.Database.IsRelational())
        {
            context.Database.Migrate();
            DbInitializer.Initialize(context);
        }
    }
}
