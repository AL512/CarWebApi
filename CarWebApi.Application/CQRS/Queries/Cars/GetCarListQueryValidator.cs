using FluentValidation;

namespace CarWebApi.CQRS.Queries.Cars;

/// <summary>
/// Проверка параметров списка автомобилей
/// </summary>
public class GetCarListQueryValidator : AbstractValidator<GetCarListQuery>
{
    private static readonly string[] SortFields = ["name", "pow", "price"];

    public GetCarListQueryValidator()
    {
        RuleFor(query => query.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(query => query.SortBy)
            .Must(sortBy => string.IsNullOrWhiteSpace(sortBy)
                            || SortFields.Contains(sortBy.Trim(), StringComparer.OrdinalIgnoreCase))
            .WithMessage("sortBy must be one of: name, pow, price.");

        RuleFor(query => query.SortDir)
            .Must(sortDir => string.IsNullOrWhiteSpace(sortDir)
                             || sortDir.Equals("asc", StringComparison.OrdinalIgnoreCase)
                             || sortDir.Equals("desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("sortDir must be asc or desc.");

        RuleFor(query => query.MaxPower)
            .GreaterThanOrEqualTo(query => query.MinPower!.Value)
            .When(query => query.MinPower.HasValue && query.MaxPower.HasValue);

        RuleFor(query => query.MaxPrice)
            .GreaterThanOrEqualTo(query => query.MinPrice!.Value)
            .When(query => query.MinPrice.HasValue && query.MaxPrice.HasValue);
    }
}
