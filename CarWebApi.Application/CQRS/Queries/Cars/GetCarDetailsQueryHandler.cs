using CarWebApi.Exceptions;
using CarWebApi.Models.Cars;
using CarWebApi.Repositories.Interfaces;

namespace CarWebApi.CQRS.Queries.Cars;

/// <summary>
/// Обработчик запроса автомобиля
/// </summary>
public class GetCarDetailsQueryHandler(ICarRepository cars, IMapper mapper)
    : IRequestHandler<GetCarDetailsQuery, CarDetails>
{
    public async Task<CarDetails> Handle(GetCarDetailsQuery request, CancellationToken cancellationToken)
    {
        var entity = await cars.GetByIdAsync(request.Id, cancellationToken);
        if (entity == null)
        {
            throw new NotFoundException(nameof(Car), request.Id);
        }

        return mapper.Map<CarDetails>(entity);
    }
}
