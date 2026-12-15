using CarWebApi.Exceptions;
using CarWebApi.Models.Cars;
using CarWebApi.Repositories.Interfaces;

namespace CarWebApi.CQRS.Commands.Cars;

/// <summary>
/// Обработчик команды удаления автомобиля
/// </summary>
public class DeleteCarCommandHandler(ICarRepository cars) : IRequestHandler<DeleteCarCommand>
{
    public async Task Handle(DeleteCarCommand request, CancellationToken cancellationToken)
    {
        var entity = await cars.GetByIdAsync(request.Id, cancellationToken);
        if (entity == null)
        {
            throw new NotFoundException(nameof(Car), request.Id);
        }

        await cars.DeleteAsync(entity, cancellationToken);
    }
}
