using CarWebApi.Models.Brands;

namespace CarWebApi.Repositories.Interfaces;

/// <summary>
/// Репозиторий марок автомобилей
/// </summary>
public interface IBrandRepository
{
    Task<Brand?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Brand>> GetAllAsync(CancellationToken cancellationToken = default);

    Task AddAsync(Brand brand, CancellationToken cancellationToken = default);

    Task UpdateAsync(Brand brand, CancellationToken cancellationToken = default);

    Task DeleteAsync(Brand brand, CancellationToken cancellationToken = default);
}
