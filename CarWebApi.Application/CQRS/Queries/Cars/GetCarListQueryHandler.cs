using CarWebApi.Extensions;
using CarWebApi.Models.Cars;
using CarWebApi.PageParams;
using CarWebApi.Repositories.Interfaces;
using CarWebApi.Requests;

namespace CarWebApi.CQRS.Queries.Cars;

/// <summary>
/// Обработчик списка автомобилей
/// </summary>
public class GetCarListQueryHandler(IUnitOfWorkCarApi unitOfWork, IMapper mapper)
    : IRequestHandler<GetCarListQuery, PagedRequest<CarLookupDto>>
{
    public async Task<PagedRequest<CarLookupDto>> Handle(GetCarListQuery request, CancellationToken cancellationToken)
    {
        var filter = new CarFilterParams()
            .WithPower(request.MinPower, request.MaxPower)
            .WithPrice(request.MinPrice, request.MaxPrice);

        var pagination = new PaginationParams
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };

        var sort = new SortParams
        {
            SortBy = MapSortField(request.SortBy),
            IsAscending = !string.Equals(request.SortDir, "desc", StringComparison.OrdinalIgnoreCase)
        };

        var repository = unitOfWork.GetRepository<Car>();
        var pagedResult = await repository.GetPagedAsync(pagination, sort, filter, cancellationToken);

        return new PagedRequest<CarLookupDto>
        {
            Items = mapper.Map<List<CarLookupDto>>(pagedResult.Items),
            TotalCount = pagedResult.TotalCount,
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize
        };
    }

    private static string? MapSortField(string? sortBy) => sortBy?.Trim().ToLowerInvariant() switch
    {
        "name" => nameof(Car.Name),
        "pow" => nameof(Car.Pow),
        "price" => nameof(Car.Price),
        _ => null
    };
}
