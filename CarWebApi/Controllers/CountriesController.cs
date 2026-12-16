using AutoMapper;
using CarWebApi.CQRS.Commands.Countries;
using CarWebApi.CQRS.Queries.Countries;
using CarWebApi.Models.Countries;
using CarWebApi.Queries.Countries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarWebApi.Controllers;

/// <summary>
/// Контроллер для работы со странами производителям автомобилей
/// </summary>
[Authorize]
[ApiController]
[Route("api/countries")]
public class CountriesController(IMapper mapper, IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Получить список стран производителей
    /// </summary>
    /// <returns>Список стран</returns>
    /// <response code="200">Success</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CountryList>>> Get()
    {
        var vm = await mediator.Send(new GetCountryListQuery());
        return Ok(vm);
    }

    /// <summary>
    /// Получить страну производителя по ИД
    /// </summary>
    /// <param name="id">ИД страны</param>
    /// <returns>страна</returns>
    /// <response code="200">Success</response>
    /// <response code="404">страна не найдена</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id}")]
    public async Task<ActionResult<CountryDetails>> Get(Guid id)
    {
        var vm = await mediator.Send(new GetCountryDetailsQuery { Id = id });
        return Ok(vm);
    }

    /// <summary>
    /// Добавить страну производителя
    /// </summary>
    /// <param name="createCountryDto">Модель данных страны</param>
    /// <returns>ИД страны</returns>
    /// <response code="201">Success</response>
    /// <response code="400">данные не прошли проверку</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Country>> Create([FromBody] CreateCountryDto createCountryDto)
    {
        var command = mapper.Map<CreateCountryCommand>(createCountryDto);
        var countryId = await mediator.Send(command);
        return Created($"/api/countries/{countryId}", countryId);
    }

    /// <summary>
    /// Обновить страну производителя
    /// </summary>
    /// <param name="updateCountryDto">Модель обновления страны производителя от клиента</param>
    /// <returns>Ничего не возвращаем</returns>
    /// <response code="204">Success</response>
    /// <response code="400">данные не прошли проверку</response>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update([FromBody] UpdateCountryDto updateCountryDto)
    {
        var command = mapper.Map<UpdateCountryCommand>(updateCountryDto);
        await mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Удалить страну производителя
    /// </summary>
    /// <param name="id">ИД страны производителя</param>
    /// <returns>Ничего не возвращаем</returns>
    /// <response code="204">Success</response>
    /// <response code="404">страна не найдена</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Country>> Delete(Guid id)
    {
        await mediator.Send(new DeleteCountryCommand { Id = id });
        return NoContent();
    }
}
