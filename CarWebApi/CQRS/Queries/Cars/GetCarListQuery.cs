using CarWebApi.Models.Cars;
using CarWebApi.Requests;

namespace CarWebApi.CQRS.Queries.Cars;

/// <summary>
/// Список автомобилей с фильтром, сортировкой и страницей
/// </summary>
public class GetCarListQuery : IRequest<PagedRequest<CarLookupDto>>
{
    public int? MinPower { get; set; }
    public int? MaxPower { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SortBy { get; set; }
    public string? SortDir { get; set; }
}
