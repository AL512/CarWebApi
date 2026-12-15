using CarWebApi.Models.Brands;
using CarWebApi.Repositories.Interfaces;

namespace CarWebApi.CQRS.Queries.Brands;

/// <summary>
/// Обработчик запроса списка марок автомобиля
/// </summary>
public class GetBrandListQueryHandler(IBrandRepository brands, IMapper mapper)
    : IRequestHandler<GetBrandListQuery, BrandList>
{
    public async Task<BrandList> Handle(GetBrandListQuery request, CancellationToken cancellationToken)
    {
        var entities = await brands.GetAllAsync(cancellationToken);
        return new BrandList { Brands = mapper.Map<List<BrandLookupDto>>(entities) };
    }
}
