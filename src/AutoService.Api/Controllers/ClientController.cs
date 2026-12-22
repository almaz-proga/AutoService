using AutoService.Application.Clients;
using AutoService.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class ClientController(IClientService clients) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ClientResponse>>> Search(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        return Ok(await clients.SearchAsync(search, page, pageSize, ct));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientResponse>> GetById(int id, CancellationToken ct)
    {
        return Ok(await clients.GetByIdAsync(id, ct));
    }

    [HttpPost]
    public async Task<ActionResult<ClientResponse>> Create(
        CreateClientRequest request, CancellationToken ct)
    {
        var created = await clients.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClientResponse>> Update(
        int id, UpdateClientRequest request, CancellationToken ct)
    {
        return Ok(await clients.UpdateAsync(id, request, ct));
    }
}
