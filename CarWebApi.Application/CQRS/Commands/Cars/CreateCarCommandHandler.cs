using CarWebApi.Models.Cars;
using CarWebApi.Repositories.Interfaces;

namespace CarWebApi.CQRS.Commands.Cars;

/// <summary>
/// Обработчик команды добавления автомобиля
/// </summary>
public class CreateCarCommandHandler(ICarRepository cars) : IRequestHandler<CreateCarCommand, Guid>
{
    public async Task<Guid> Handle(CreateCarCommand request, CancellationToken cancellationToken)
    {
        var entity = new Car
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            BrandId = request.BrandId,
            Brand = request.Brand,
            Long = request.Long,
            Pow = request.Pow,
            Price = request.Price,
            CreationDate = DateTime.UtcNow,
            ModifiedDate = null,
        };

        await cars.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}
