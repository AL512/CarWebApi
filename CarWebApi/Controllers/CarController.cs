using CarWebApi.CQRS.Commands.Cars;
using CarWebApi.CQRS.Queries.Cars;
using CarWebApi.CQRS.QueriesParam;
using CarWebApi.Extensions;
using CarWebApi.Models.Cars;
using CarWebApi.PageParams;
using CarWebApi.Requests;
using Microsoft.AspNetCore.Mvc;

namespace CarWebApi.Controllers;

/// <summary>
/// Контроллер для работы с автомобилями
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CarController(IMapper mapper, IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Получить список автомобилей
    /// </summary>
    /// <returns>Список автомобилей</returns>
    /// <response code="200">Success</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<CarList>> Get()
    {
        var vm = await mediator.Send(new GetCarListQuery());
        return Ok(vm);
    }

    /// <summary>
    /// Получить список автомобилей с фильтром по мощности двигателя
    /// </summary>
    /// <returns>Список автомобилей с фильтром по мощности двигателя</returns>
    /// <response code="200">Success</response>
    [HttpPost("powerQuery")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedRequest<CarLookupWithPowerDto>>> GetWithPower(GetWithPowerQuery powerQuery)
    {
        var query = new GetCarListPagedWithPowerQuery()
        {
            Filter = new CarFilterParams().WithPower(powerQuery.minPower, powerQuery.maxPower),
            Pagination = powerQuery.paginationParams,
            Sort = new SortParams() { SortBy = powerQuery.sort }
        };
        var vm = await mediator.Send(query);
        return Ok(vm);
    }

    /// <summary>
    /// Получить список автомобилей с фильтром по стоимости
    /// </summary>
    /// <returns>Список автомобилей с фильтром по стоимости</returns>
    /// <response code="200">Success</response>
    [HttpPost("priceQuery")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedRequest<CarLookupWithPriceDto>>> GetWithPrice(GetWithPriceQuery priceQuery)
    {
        var query = new GetCarListPagedWithPriceQuery()
        {
            Filter = new CarFilterParams().WithPrice(priceQuery.minPrice, priceQuery.maxPrice),
            Pagination = priceQuery.paginationParams,
            Sort = new SortParams() { SortBy = priceQuery.sort }
        };
        var vm = await mediator.Send(query);
        return Ok(vm);
    }

    /// <summary>
    /// Получить список автомобилей с фильтром по стоимости и мощности двигателя
    /// </summary>
    /// <returns>Список автомобилей с фильтром по стоимости и мощности двигателя</returns>
    /// <response code="200">Success</response>
    [HttpPost("detailsQuery")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedRequest<CarLookupWithDetailsDto>>> GetWithDetails(
        GetWithDetailsQuery detailsQuery)
    {
        var query = new GetCarListPagedWithDetailsQuery()
        {
            Filter = new CarFilterParams().WithCustomFilter(car =>
                (car.Price >= detailsQuery.minPrice &&
                 car.Price <= detailsQuery.maxPrice) &&
                (car.Pow >= detailsQuery.minPrice &&
                 car.Pow <= detailsQuery.maxPower)),

            Pagination = detailsQuery.paginationParams,
            Sort = new SortParams() { SortBy = detailsQuery.sort }
        };
        var vm = await mediator.Send(query);
        return Ok(vm);
    }

    /// <summary>
    /// Получить автомобиль по ИД
    /// </summary>
    /// <param name="id">ИД автомобиля</param>
    /// <returns>автомобиль</returns>
    /// <response code="200">Success</response>
    /// <response code="404">автомобиль не найден</response>
    [HttpGet("id")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CarDetails>> Get(Guid id)
    {
        var vm = await mediator.Send(new GetCarDetailsQuery { Id = id });
        return Ok(vm);
    }

    /// <summary>
    /// Создать автомобиль
    /// </summary>
    /// <param name="createCarDto">Модель данных автомобиля</param>
    /// <returns>ИД автомобиля</returns>
    /// <response code="201">Success</response>
    /// <response code="400">данные не прошли проверку</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateCarDto createCarDto)
    {
        var command = mapper.Map<CreateCarCommand>(createCarDto);
        var carId = await mediator.Send(command);
        return Ok(carId);
    }

    /// <summary>
    /// Обновить автомобиль
    /// </summary>
    /// <param name="updateCarDto">Модель обновления автомобиля от клиента</param>
    /// <returns>Ничего не возвращаем</returns>
    /// <response code="204">Success</response>
    /// <response code="400">данные не прошли проверку</response>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update([FromBody] UpdateCarDto updateCarDto)
    {
        var command = mapper.Map<UpdateCarCommand>(updateCarDto);
        await mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Удалить автомобиль
    /// </summary>
    /// <param name="id">ИД автомобиля</param>
    /// <returns>Ничего не возвращаем</returns>
    /// <response code="204">Success</response>
    /// <response code="404">автомобиль не найден</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new DeleteCarCommand { Id = id });
        return NoContent();
    }
}
