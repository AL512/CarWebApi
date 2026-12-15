using CarWebApi.Database;
using CarWebApi.Models.Brands;
using CarWebApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarWebApi.Repositories;

/// <summary>
/// Репозиторий марок автомобилей
/// </summary>
public class BrandRepository(CarApiDbContext context) : IBrandRepository
{
    public Task<Brand?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Brands
            .AsNoTracking()
            .FirstOrDefaultAsync(brand => brand.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Brand>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Brands
            .AsNoTracking()
            .Include(brand => brand.Country)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Brand brand, CancellationToken cancellationToken = default)
    {
        context.Brands.Add(brand);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Brand brand, CancellationToken cancellationToken = default)
    {
        context.Brands.Update(brand);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Brand brand, CancellationToken cancellationToken = default)
    {
        context.Brands.Remove(brand);
        await context.SaveChangesAsync(cancellationToken);
    }
}
