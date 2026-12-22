using System;
using System.Collections.Generic;
using System.Text;

using AutoService.Application.Common;

namespace AutoService.Application.Clients;

public interface IClientService
{
    Task<ClientResponse> CreateAsync(CreateClientRequest request, CancellationToken ct);
    Task<ClientResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<PagedResult<ClientResponse>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct);
    Task<ClientResponse> UpdateAsync(int id, UpdateClientRequest request, CancellationToken ct);

}
