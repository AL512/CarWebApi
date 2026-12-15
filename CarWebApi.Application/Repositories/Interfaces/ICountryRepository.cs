using CarWebApi.Models.Countries;

namespace CarWebApi.Repositories.Interfaces;

/// <summary>
/// Репозиторий стран производителей
/// </summary>
public interface ICountryRepository
{
    Task<Country?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Country>> GetAllAsync(CancellationToken cancellationToken = default);

    Task AddAsync(Country country, CancellationToken cancellationToken = default);

    Task UpdateAsync(Country country, CancellationToken cancellationToken = default);

    Task DeleteAsync(Country country, CancellationToken cancellationToken = default);
}
