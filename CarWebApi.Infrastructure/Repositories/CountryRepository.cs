using CarWebApi.Database;
using CarWebApi.Models.Countries;
using CarWebApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarWebApi.Repositories;

/// <summary>
/// Репозиторий стран производителей
/// </summary>
public class CountryRepository(CarApiDbContext context) : ICountryRepository
{
    public Task<Country?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Countries
            .AsNoTracking()
            .FirstOrDefaultAsync(country => country.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Country>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Countries
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Country country, CancellationToken cancellationToken = default)
    {
        context.Countries.Add(country);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Country country, CancellationToken cancellationToken = default)
    {
        context.Countries.Update(country);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Country country, CancellationToken cancellationToken = default)
    {
        context.Countries.Remove(country);
        await context.SaveChangesAsync(cancellationToken);
    }
}
