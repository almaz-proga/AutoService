using System;
using System.Collections.Generic;
using System.Text;

using AutoService.Application.Cars;
using AutoService.Domain.Entities;
using AutoService.Domain.Common;
using AutoService.Application.Common;
using AutoService.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Tests.Application;

public class CarServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenRequestIsValid_SavesCar()
    {
        // Arrange
        await using var database = 
            await SqliteTestDatabase.CreateAsync();

        var service = new CarService(database.DbContext);

        var client = new Client(
            fullname: "Bill",
            phone: "+799123456",
            email: "billington@gmail.ru");

        database.DbContext.Clients.Add(client);
        await database.DbContext.SaveChangesAsync();

        var request = new CreateCarRequest(
            "Volkswagen",
            "Passat",
            2002,
            "WVWZZZ3CZLE123456",
            "A123BC",
            200_000);

        // Act
        var result = await service.CreateAsync(
            client.Id,
            request,
            CancellationToken.None);

        // Assert
        Assert.True(result.Id > 0);

        var savedCar = await database.DbContext.Cars
            .AsNoTracking()
            .SingleAsync();

        Assert.Equal("Volkswagen", savedCar.Make);
        Assert.Equal("Passat", savedCar.Model);
        Assert.Equal(2002, savedCar.Year);
        Assert.Equal("WVWZZZ3CZLE123456", savedCar.Vin);
        Assert.Equal("A123BC", savedCar.LicensePlate);
        Assert.Equal(200_000, savedCar.Mileage);

        Assert.Equal(client.Id, savedCar.ClientId);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCarDoesNotExist_ThrowsNotFoundException()
    {
       //Arrange
       await using var database =
            await SqliteTestDatabase.CreateAsync();

        var service = new CarService(database.DbContext);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => service.GetByIdAsync(999, CancellationToken.None));
    }

    [Fact]
    public async Task GetByClientAsync_WhenClientDoesNotExist_ThrowsNotFoundException()
    {
        //Arrange
        await using var database =
             await SqliteTestDatabase.CreateAsync();

        var service = new CarService(database.DbContext);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => service.GetByClientAsync(999, CancellationToken.None));
    }

    [Fact]
    public async Task GetByClientAsync_WhenClientHasNoCars_ReturnsEmptyCollection()
    {
        //Arrange
        await using var database =
             await SqliteTestDatabase.CreateAsync();

        var service = new CarService(database.DbContext);

        var client = new Client(
            fullname: "Bill",
            phone: "+799123456",
            email: "billington@gmail.ru");

        database.DbContext.Clients.Add(client);
        await database.DbContext.SaveChangesAsync();

        // Act
        var result = await service.GetByClientAsync(client.Id, CancellationToken.None);

        //Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task CreateAsync_WhenClientDoesNotExist_ThrowsNotFoundException()
    {
        //Arrange
        await using var database = 
            await SqliteTestDatabase.CreateAsync();

        var service = new CarService(database.DbContext);

        var request = new CreateCarRequest(
            "Volkswagen",
            "Passat",
            2002,
            "WVWZZZ3CZLE123456",
            "A123BC",
            200_000);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => service.CreateAsync(999,request, CancellationToken.None));
    }

    [Fact]
    public async Task SearchAsync_WhenMatchingCarsExist_ReturnMatchingCars()
    {
        // Arrange
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var service = new CarService(database.DbContext);

        var client = new Client(
            fullname: "Bill",
            phone: "+799123456",
            email: "billington@gmail.ru");

        database.DbContext.Clients.Add(client);
        await database.DbContext.SaveChangesAsync();

        var car = new Car(
            client.Id,
            "Volkswagen",
            "Passat",
            2002,
            "WVWZZZ3CZLE123456",
            "A123BC",
            200_000
            );
        database.DbContext.Cars.Add(car);
        await database.DbContext.SaveChangesAsync();

        // Act
        var result = await service.SearchAsync(
            "Volkswagen", 1, 10,
            CancellationToken.None);

        // Assert
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task UpdateMileageAsync_WhenMileageIncreases_UpdateMileage()
    {
        // Arrange
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var service = new CarService(database.DbContext);

        var client = new Client(
            fullname: "Bill",
            phone: "+799123456",
            email: "billington@gmail.ru");
        
        database.DbContext.Clients.Add(client);
        await database.DbContext.SaveChangesAsync();

        var car = new Car(
            client.Id,
            "Volkswagen",
            "Passat",
            2002,
            "WVWZZZ3CZLE123456",
            "A123BC",
            200_000
            );
        database.DbContext.Cars.Add(car);
        await database.DbContext.SaveChangesAsync();

        var request = new UpdateMileageRequest(201_000);

        // Act
        await service.UpdateMileageAsync(car.Id, request,
            CancellationToken.None);

        // Assert
        var updatedCar = await database.DbContext.Cars.AsNoTracking()
            .SingleAsync(c => c.Id == car.Id);

        Assert.Equal(201_000, updatedCar.Mileage);
    }

    [Fact]
    public async Task UpdateAsync_WhenLicensePlateIsValid_UpdatesLicensePlate()
    {
        // Arrange
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var service = new CarService(database.DbContext);

        var client = new Client(
            fullname: "Bill",
            phone: "+799123456",
            email: "billington@gmail.ru");

        database.DbContext.Clients.Add(client);
        await database.DbContext.SaveChangesAsync();

        var car = new Car(
            client.Id,
            "Volkswagen",
            "Passat",
            2002,
            "WVWZZZ3CZLE123456",
            "A123BC",
            200_000
            );
        database.DbContext.Cars.Add(car);
        await database.DbContext.SaveChangesAsync();

        var request = new UpdateCarRequest("C321BA");

        // Act
        var result = await service.UpdateAsync(car.Id, request,
            CancellationToken.None);

        // Assert
        var updatedCar = await database.DbContext.Cars
            .AsNoTracking()
            .SingleAsync(c => c.Id == car.Id);

        Assert.Equal("C321BA", updatedCar.LicensePlate);
    }

    [Fact]
    public async Task UpdateMileageAsync_WhenMileageDecreases_ThrowsDomainException()
    {
        // Arrange
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var service = new CarService(database.DbContext);

        var client = new Client(
            fullname: "Bill",
            phone: "+799123456",
            email: "billington@gmail.ru");

        database.DbContext.Clients.Add(client);
        await database.DbContext.SaveChangesAsync();

        var car = new Car(
            client.Id,
            "Volkswagen",
            "Passat",
            2002,
            "WVWZZZ3CZLE123456",
            "A123BC",
            200_000
            );
        database.DbContext.Cars.Add(car);
        await database.DbContext.SaveChangesAsync();

        var request = new UpdateMileageRequest(190_000);

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(
            () => service.UpdateMileageAsync(car.Id, request, CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_WhenVinAlreadyExists_ThrowsConflictException()
    {
        // Arrange
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var service = new CarService(database.DbContext);

        var client = new Client(
            fullname: "Bill",
            phone: "+799123456",
            email: "billington@gmail.ru");

        database.DbContext.Clients.Add(client);
        await database.DbContext.SaveChangesAsync();

        var car = new Car(
            client.Id,
            "Volkswagen",
            "Passat",
            2002,
            "WVWZZZ3CZLE123456",
            "A123BC",
            200_000
            );
        database.DbContext.Cars.Add(car);
        await database.DbContext.SaveChangesAsync();

        var request = new CreateCarRequest("BMW", "M5", 2012, "WVWZZZ3CZLE123456", "C321BA", 250_000);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => service.CreateAsync(client.Id, request, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateMileageAsync_WhenCarDoesNotExist_ThrowsNotFoundException()
    {
        //Arrange
        await using var database =
             await SqliteTestDatabase.CreateAsync();

        var service = new CarService(database.DbContext);

        var request = new UpdateMileageRequest(210_000);
        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => service.UpdateMileageAsync(999, request, CancellationToken.None));
    }
}
