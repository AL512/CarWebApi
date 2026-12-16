using AutoMapper;
using CarWebApi.CQRS.Commands.Brands;
using CarWebApi.CQRS.Queries.Brands;
using CarWebApi.Models.Brands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarWebApi.Controllers;

/// <summary>
/// Контроллер для работы с марками автомобилей
/// </summary>
[Authorize]
[ApiController]
[Route("api/brands")]
public class BrandController(IMapper mapper, IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Получить список марок автомобилей
    /// </summary>
    /// <returns>Список марок автомобилей</returns>
    /// <response code="200">Success</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<BrandList>> Get()
    {
        var vm = await mediator.Send(new GetBrandListQuery());
        return Ok(vm);
    }

    /// <summary>
    /// Получить марку автомобиля по ИД
    /// </summary>
    /// <param name="id">ИД марки автомобиля</param>
    /// <returns>Марка автомобиля</returns>
    /// <response code="200">Success</response>
    /// <response code="404">марка не найдена</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BrandDetails>> Get(Guid id)
    {
        var vm = await mediator.Send(new GetBrandDetailsQuery { Id = id });
        return Ok(vm);
    }

    /// <summary>
    /// Создать марку автомобиля
    /// </summary>
    /// <param name="createBrandDto">Модель данных марки автомобиля</param>
    /// <returns>ИД марки автомобиля</returns>
    /// <response code="201">Success</response>
    /// <response code="400">данные не прошли проверку</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateBrandDto createBrandDto)
    {
        var command = mapper.Map<CreateBrandCommand>(createBrandDto);
        var brandId = await mediator.Send(command);
        return Created($"/api/brands/{brandId}", brandId);
    }

    /// <summary>
    /// Обновить марку автомобиля
    /// </summary>
    /// <param name="updateBrandDto">Модель обновления марки автомобиля от клиента</param>
    /// <returns>Ничего не возвращаем</returns>
    /// <response code="204">Success</response>
    /// <response code="400">данные не прошли проверку</response>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update([FromBody] UpdateBrandDto updateBrandDto)
    {
        var command = mapper.Map<UpdateBrandCommand>(updateBrandDto);
        await mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Удалить марку автомобиля
    /// </summary>
    /// <param name="id">ИД марки автомобиля</param>
    /// <returns>Ничего не возвращаем</returns>
    /// <response code="204">Success</response>
    /// <response code="404">марка не найдена</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new DeleteBrandCommand { Id = id });
        return NoContent();
    }
}
