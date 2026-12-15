using CarWebApi.Models.Brands;
using CarWebApi.Repositories.Interfaces;

namespace CarWebApi.CQRS.Commands.Brands;

/// <summary>
/// Обработчик команды добавления марки автомобиля
/// </summary>
public class CreateBrandCommandHandler(IBrandRepository brands) : IRequestHandler<CreateBrandCommand, Guid>
{
    public async Task<Guid> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
    {
        var entity = new Brand
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            CountryId = request.CountryId,
            Country = request.Country,
            CreationDate = DateTime.UtcNow,
            ModifiedDate = null,
        };

        await brands.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}
