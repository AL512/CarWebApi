using CarWebApi.Models.Countries;
using CarWebApi.Queries.Countries;
using CarWebApi.Repositories.Interfaces;

namespace CarWebApi.CQRS.Queries.Countries;

/// <summary>
/// Обработчик запроса списка стран производителей
/// </summary>
public class GetCountryListQueryHandler(ICountryRepository countries, IMapper mapper)
    : IRequestHandler<GetCountryListQuery, CountryList>
{
    public async Task<CountryList> Handle(GetCountryListQuery request, CancellationToken cancellationToken)
    {
        var entities = await countries.GetAllAsync(cancellationToken);
        return new CountryList { Countries = mapper.Map<List<CountryLookupDto>>(entities) };
    }
}
