using CarWebApi.Models.Countries;
using CarWebApi.Repositories.Interfaces;

namespace CarWebApi.CQRS.Commands.Countries;

/// <summary>
/// Обработчик команды изменения страны производителя
/// </summary>
public class UpdateCountryCommandHandler(ICountryRepository countries) : IRequestHandler<UpdateCountryCommand>
{
    public async Task Handle(UpdateCountryCommand request, CancellationToken cancellationToken)
    {
        var entity = await countries.GetByIdAsync(request.Id, cancellationToken);
        if (entity == null)
        {
            return;
        }

        entity.Name = request.Name;
        entity.ModifiedDate = DateTime.UtcNow;
        await countries.UpdateAsync(entity, cancellationToken);
    }
}
