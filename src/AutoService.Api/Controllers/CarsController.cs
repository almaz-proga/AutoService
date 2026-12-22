using AutoService.Application.Cars;
using AutoService.Application.Clients;
using AutoService.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController(ICarService cars) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ClientResponse>>> Search(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pagrSize = 20,
        CancellationToken ct = default)
    {
        return Ok(await cars.SearchAsync(search, page, pagrSize, ct));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CarResponse>> GetById(int id, CancellationToken ct)
    {
        return Ok(await cars.GetByIdAsync(id, ct));
    }

    [HttpGet("/api/clients/{clientId:int}/cars")]
    public async Task<ActionResult<IReadOnlyList<CarResponse>>> GetByClient(int clientId, CancellationToken ct)
    {
        return Ok(await cars.GetByClientAsync(clientId, ct));   
    }

    [HttpPost("/api/clients/{clientId:int}/cars")]
    public async Task<ActionResult<CarResponse>> Create(
        int clientId, CreateCarRequest request, CancellationToken ct)
    {
        var created = await cars.CreateAsync(clientId, request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CarResponse>> Update(
        int id, UpdateCarRequest request, CancellationToken ct)
    {
        return Ok(await cars.UpdateAsync(id, request, ct));
    }

    public async Task<ActionResult<CarResponse>> UpdateMileage(
        int id, UpdateMileageRequest request, CancellationToken ct)
    {
        return Ok(await cars.UpdateMileageAsync(id, request, ct));
    }
}
