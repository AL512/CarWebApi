namespace CarWebApi.Repositories;

/// <summary>
/// Параметры страницы списка автомобилей
/// </summary>
public sealed record CarPageQuery(
    int? MinPower,
    int? MaxPower,
    decimal? MinPrice,
    decimal? MaxPrice,
    int PageNumber,
    int PageSize,
    string? SortBy,
    bool Ascending);
