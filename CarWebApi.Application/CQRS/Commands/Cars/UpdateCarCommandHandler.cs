using CarWebApi.Exceptions;
using CarWebApi.Models.Cars;
using CarWebApi.Repositories.Interfaces;

namespace CarWebApi.CQRS.Commands.Cars;

/// <summary>
/// Обработчик команды изменения автомобиля
/// </summary>
public class UpdateCarCommandHandler(ICarRepository cars) : IRequestHandler<UpdateCarCommand>
{
    public async Task Handle(UpdateCarCommand request, CancellationToken cancellationToken)
    {
        var entity = await cars.GetByIdAsync(request.Id, cancellationToken);
        if (entity == null)
        {
            throw new NotFoundException(nameof(Car), request.Id);
        }

        entity.Name = request.Name;
        entity.BrandId = request.BrandId;
        entity.Brand = request.Brand;
        entity.Pow = request.Pow;
        entity.Long = request.Long;
        entity.Price = request.Price;
        entity.ModifiedDate = DateTime.UtcNow;

        await cars.UpdateAsync(entity, cancellationToken);
    }
}
