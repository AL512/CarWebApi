using CarWebApi.Exceptions;
using CarWebApi.Models.Countries;
using CarWebApi.Repositories.Interfaces;

namespace CarWebApi.CQRS.Commands.Countries;

/// <summary>
/// Обработчик команды удаления страны производителя
/// </summary>
public class DeleteCountryCommandHandler(ICountryRepository countries) : IRequestHandler<DeleteCountryCommand>
{
    public async Task Handle(DeleteCountryCommand request, CancellationToken cancellationToken)
    {
        var entity = await countries.GetByIdAsync(request.Id, cancellationToken);
        if (entity == null)
        {
            throw new NotFoundException(nameof(Country), request.Id);
        }

        await countries.DeleteAsync(entity, cancellationToken);
    }
}
