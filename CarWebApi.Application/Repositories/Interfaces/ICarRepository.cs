using CarWebApi.Models.Cars;
using CarWebApi.Requests;

namespace CarWebApi.Repositories.Interfaces;

/// <summary>
/// Репозиторий автомобилей
/// </summary>
public interface ICarRepository
{
    Task<Car?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedRequest<Car>> GetPageAsync(CarPageQuery query, CancellationToken cancellationToken = default);

    Task AddAsync(Car car, CancellationToken cancellationToken = default);

    Task UpdateAsync(Car car, CancellationToken cancellationToken = default);

    Task DeleteAsync(Car car, CancellationToken cancellationToken = default);
}
