using CarWebApi.Exceptions;
using CarWebApi.Models.Brands;
using CarWebApi.Repositories.Interfaces;

namespace CarWebApi.CQRS.Commands.Brands;

/// <summary>
/// Обработчик команды изменения марки авто
/// </summary>
public class UpdateBrandCommandHandler(IBrandRepository brands) : IRequestHandler<UpdateBrandCommand>
{
    public async Task Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
    {
        var entity = await brands.GetByIdAsync(request.Id, cancellationToken);
        if (entity == null)
        {
            throw new NotFoundException(nameof(Brand), request.Id);
        }

        entity.Name = request.Name;
        entity.CountryId = request.CountryId;
        entity.Country = request.Country;
        entity.ModifiedDate = DateTime.UtcNow;

        await brands.UpdateAsync(entity, cancellationToken);
    }
}
