using CarWebApi.Database;
using CarWebApi.Models.Cars;
using CarWebApi.Repositories;
using CarWebApi.Repositories.Interfaces;
using CarWebApi.Requests;
using Microsoft.EntityFrameworkCore;

namespace CarWebApi.Repositories;

/// <summary>
/// Репозиторий автомобилей
/// </summary>
public class CarRepository(CarApiDbContext context) : ICarRepository
{
    public Task<Car?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Cars
            .AsNoTracking()
            .FirstOrDefaultAsync(car => car.Id == id, cancellationToken);
    }

    public async Task<PagedRequest<Car>> GetPageAsync(CarPageQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Car> cars = context.Cars
            .AsNoTracking()
            .Include(car => car.Brand);

        if (query.MinPower.HasValue)
        {
            cars = cars.Where(car => car.Pow >= query.MinPower.Value);
        }

        if (query.MaxPower.HasValue)
        {
            cars = cars.Where(car => car.Pow <= query.MaxPower.Value);
        }

        if (query.MinPrice.HasValue)
        {
            cars = cars.Where(car => car.Price >= query.MinPrice.Value);
        }

        if (query.MaxPrice.HasValue)
        {
            cars = cars.Where(car => car.Price <= query.MaxPrice.Value);
        }

        var totalCount = await cars.CountAsync(cancellationToken);
        cars = ApplySort(cars, query.SortBy, query.Ascending);

        var items = await cars
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedRequest<Car>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task AddAsync(Car car, CancellationToken cancellationToken = default)
    {
        context.Cars.Add(car);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Car car, CancellationToken cancellationToken = default)
    {
        context.Cars.Update(car);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Car car, CancellationToken cancellationToken = default)
    {
        context.Cars.Remove(car);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<Car> ApplySort(IQueryable<Car> cars, string? sortBy, bool ascending)
    {
        return sortBy?.Trim().ToLowerInvariant() switch
        {
            "name" => ascending ? cars.OrderBy(car => car.Name) : cars.OrderByDescending(car => car.Name),
            "pow" => ascending ? cars.OrderBy(car => car.Pow) : cars.OrderByDescending(car => car.Pow),
            "price" => ascending ? cars.OrderBy(car => car.Price) : cars.OrderByDescending(car => car.Price),
            _ => cars
        };
    }
}
