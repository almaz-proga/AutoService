using System;
using System.Collections.Generic;
using System.Text;

using AutoService.Application.Abstractions;
using AutoService.Application.Common;
using AutoService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Application.Cars;

public class CarService(IAppDbContext db) : ICarService
{
    public async Task<CarResponse> CreateAsync(int clientId, CreateCarRequest request, CancellationToken ct)
    {
        await EnsureClientExistsAsync(clientId, ct);
        
        var car = new Car(clientId, request.Make, request.Model, request.Year, request.Vin, request.LicensePlate, request.Mileage);

        if (await db.Cars.AnyAsync(c => c.Vin == car.Vin, ct))
            throw new ConflictException($"Автомобиль с VIN {car.Vin} уже зарегистрирован.");
        
        db.Cars.Add(car);
        await db.SaveChangesAsync(ct);

        return CarResponse.From(car);
    }

    public async Task<CarResponse> GetByIdAsync(int id, CancellationToken ct)
    {
        var car = await db.Cars
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new NotFoundException(nameof(Car), id);
        
        return CarResponse.From(car);
    }

    public async Task<IReadOnlyList<CarResponse>> GetByClientAsync(int clientId, CancellationToken ct)
    {
        await EnsureClientExistsAsync(clientId, ct);

        var cars = await db.Cars
            .AsNoTracking()
            .Where(c => c.ClientId == clientId)
            .OrderBy(c => c.Model)
            .ToListAsync(ct);

        return cars.Select(CarResponse.From).ToList();
    }

    public async Task<PagedResult<CarResponse>> SearchAsync(
        string? search, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Cars.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c =>
                c.Make.ToLower().Contains(term) || 
                c.Model.ToLower().Contains(term) ||
                c.LicensePlate.ToLower().Contains(term) ||
                c.Vin.ToLower().Contains(term));
        }

        var total = await query.CountAsync(ct);

        var cars = await query
            .OrderBy(c => c.Make)
            .ThenBy(c => c.Model)
            .ThenBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<CarResponse>(cars.Select(CarResponse.From).ToList(), page, pageSize, total);
    }

    public async Task<CarResponse> UpdateAsync(int id, UpdateCarRequest request, CancellationToken ct)
    {
        var car = await FindTrackedAsync(id, ct);
        car.UpdateDetails(request.LicensePlate);
        await db.SaveChangesAsync(ct);
        return CarResponse.From(car);
    }

    public async Task<CarResponse> UpdateMileageAsync(int id, UpdateMileageRequest request, CancellationToken ct)
    {
        var car = await FindTrackedAsync(id, ct);
        car.UpdateMileage(request.Mileage);
        await db.SaveChangesAsync(ct);
        return CarResponse.From(car);
    }

    private async Task EnsureClientExistsAsync(int clientId, CancellationToken ct)
    {
        if (!await db.Clients.AnyAsync(c => c.Id == clientId, ct))
            throw new NotFoundException(nameof(Client), clientId);
    }

    private async Task<Car> FindTrackedAsync(int id, CancellationToken ct) =>
        await db.Cars.FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new NotFoundException(nameof(Car), id);
}
