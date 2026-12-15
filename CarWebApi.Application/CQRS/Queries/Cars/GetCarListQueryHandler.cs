using CarWebApi.Models.Cars;
using CarWebApi.Repositories;
using CarWebApi.Repositories.Interfaces;
using CarWebApi.Requests;

namespace CarWebApi.CQRS.Queries.Cars;

/// <summary>
/// Обработчик списка автомобилей
/// </summary>
public class GetCarListQueryHandler(ICarRepository cars, IMapper mapper)
    : IRequestHandler<GetCarListQuery, PagedRequest<CarLookupDto>>
{
    public async Task<PagedRequest<CarLookupDto>> Handle(GetCarListQuery request, CancellationToken cancellationToken)
    {
        var page = await cars.GetPageAsync(new CarPageQuery(
            request.MinPower,
            request.MaxPower,
            request.MinPrice,
            request.MaxPrice,
            request.PageNumber,
            request.PageSize,
            request.SortBy,
            !string.Equals(request.SortDir, "desc", StringComparison.OrdinalIgnoreCase)), cancellationToken);

        return new PagedRequest<CarLookupDto>
        {
            Items = mapper.Map<List<CarLookupDto>>(page.Items),
            TotalCount = page.TotalCount,
            PageNumber = page.PageNumber,
            PageSize = page.PageSize
        };
    }
}
