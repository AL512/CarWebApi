using CarWebApi.Models.Countries;
using CarWebApi.Repositories.Interfaces;

namespace CarWebApi.CQRS.Commands.Countries;

/// <summary>
/// Обработчик команды добавления страны производителя
/// </summary>
public class CreateCountryCommandHandler(ICountryRepository countries) : IRequestHandler<CreateCountryCommand, Guid>
{
    public async Task<Guid> Handle(CreateCountryCommand request, CancellationToken cancellationToken)
    {
        var entity = new Country
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            CreationDate = DateTime.UtcNow,
            ModifiedDate = null,
        };

        await countries.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}
