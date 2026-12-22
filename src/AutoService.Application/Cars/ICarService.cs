using System;
using System.Collections.Generic;
using System.Text;

using AutoService.Application.Common;

namespace AutoService.Application.Cars;

public interface ICarService
{
    Task<CarResponse> CreateAsync(int clientId, CreateCarRequest request, CancellationToken ct);
    Task<CarResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<CarResponse>> GetByClientAsync(int clientId, CancellationToken ct);
    Task<PagedResult<CarResponse>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct);
    Task<CarResponse> UpdateAsync(int id, UpdateCarRequest request, CancellationToken ct);
    Task<CarResponse> UpdateMileageAsync(int id, UpdateMileageRequest request, CancellationToken ct);
    
}
