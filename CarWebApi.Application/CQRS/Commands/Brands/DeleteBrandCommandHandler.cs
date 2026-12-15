using CarWebApi.Exceptions;
using CarWebApi.Models.Brands;
using CarWebApi.Repositories.Interfaces;

namespace CarWebApi.CQRS.Commands.Brands;

/// <summary>
/// Обработчик команды удаления марки автомобиля
/// </summary>
public class DeleteBrandCommandHandler(IBrandRepository brands) : IRequestHandler<DeleteBrandCommand>
{
    public async Task Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
    {
        var entity = await brands.GetByIdAsync(request.Id, cancellationToken);
        if (entity == null)
        {
            throw new NotFoundException(nameof(Brand), request.Id);
        }

        await brands.DeleteAsync(entity, cancellationToken);
    }
}
