using System;
using System.Collections.Generic;
using System.Text;

using AutoService.Application.Abstractions;
using AutoService.Application.Common;
using AutoService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Application.Clients;

public class ClientService(IAppDbContext db) : IClientService
{
    public async Task<ClientResponse> CreateAsync(CreateClientRequest request, CancellationToken ct)
    {
        var client = new Client(request.FullName, request.Phone, request.Email);

        db.Clients.Add(client);
        await db.SaveChangesAsync(ct);

        return ClientResponse.From(client);

    }

    public async Task<ClientResponse> GetByIdAsync(int id, CancellationToken ct)
    {
        var client = await db.Clients.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new NotFoundException(nameof(Client), id);

        return ClientResponse.From(client);
    }

    public async Task<PagedResult<ClientResponse>> SearchAsync(
        string? search, int page, int pagesize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pagesize = Math.Clamp(pagesize, 1, 100);

        var query = db.Clients.AsNoTracking();
        
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c =>
                c.FullName.ToLower().Contains(term) || c.Phone.Contains(term));
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(c => c.FullName)
            .ThenBy(c => c.Id)
            .Skip((page - 1) * pagesize)
            .Take(pagesize)
            .Select(c => new ClientResponse(c.Id, c.FullName, c.Phone, c.Email, c.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<ClientResponse>(items, page, pagesize, total);
    }

    public async Task<ClientResponse> UpdateAsync(int id, UpdateClientRequest request, CancellationToken ct)
    {
        var client = await db.Clients.FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new NotFoundException(nameof(Client), id);

        client.UpdateContacts(request.FullName, request.Phone, request.Email);
        await db.SaveChangesAsync(ct);

        return ClientResponse.From(client);
    }


}
