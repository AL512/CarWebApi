using AutoMapper;
using CarWebApi.CQRS.Commands.Cars;
using CarWebApi.CQRS.Queries.Cars;
using CarWebApi.Models.Cars;
using CarWebApi.Requests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarWebApi.Controllers;

/// <summary>
/// Контроллер для работы с автомобилями
/// </summary>
[Authorize]
[ApiController]
[Route("api/cars")]
public class CarController(IMapper mapper, IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Получить страницу автомобилей
    /// </summary>
    /// <response code="200">Success</response>
    /// <response code="400">параметры списка не прошли проверку</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedRequest<CarLookupDto>>> Get([FromQuery] GetCarListQuery query)
    {
        var vm = await mediator.Send(query);
        return Ok(vm);
    }

    /// <summary>
    /// Получить автомобиль по ИД
    /// </summary>
    /// <param name="id">ИД автомобиля</param>
    /// <response code="200">Success</response>
    /// <response code="404">автомобиль не найден</response>
    [HttpGet("{id}")]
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
    /// <response code="201">Success</response>
    /// <response code="400">данные не прошли проверку</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateCarDto createCarDto)
    {
        var command = mapper.Map<CreateCarCommand>(createCarDto);
        var carId = await mediator.Send(command);
        return Created($"/api/cars/{carId}", carId);
    }

    /// <summary>
    /// Обновить автомобиль
    /// </summary>
    /// <param name="updateCarDto">Модель обновления автомобиля от клиента</param>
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
