using AutoService.Application.Cars;
using AutoService.Application.Clients;
using AutoService.Application.Common;
using AutoService.Domain.Entities;
using AutoService.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoService.Tests.Application;

public class ClientServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenRequestIsValid_SavesClient()
    {
        // Arrange
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var service = new ClientService(database.DbContext);

        var request = new CreateClientRequest(
            "Глициринин Григорий Базарович",
            "+79991234567",
            "Glicerin@mougus.com");

        // Act
        var result = await service.CreateAsync(
            request,
            CancellationToken.None);

        // Assert
        Assert.True(result.Id > 0);

        var savedClient = await database.DbContext.Clients
            .AsNoTracking()
            .SingleAsync();

        Assert.Equal("Глициринин Григорий Базарович", savedClient.FullName);
        Assert.Equal("+79991234567", savedClient.Phone);
        Assert.Equal("Glicerin@mougus.com", savedClient.Email);

        Assert.Equal("Глициринин Григорий Базарович", result.FullName);
        Assert.Equal("+79991234567", result.Phone);
        Assert.Equal("Glicerin@mougus.com", result.Email);
    }

    [Fact]
    public async Task GetByIdAsync_WhenClientDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var service = new ClientService(database.DbContext);

        await Assert.ThrowsAsync<NotFoundException>(
            () => service.GetByIdAsync(999, CancellationToken.None));
    }

    [Fact]
    public async Task GetByIdAsync_WhenClientExists_ReturnsClient()
    {
        // Arrange
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var service = new ClientService(database.DbContext);

        var client = new Client(
            fullname: "Bill",
            phone: "+799123456",
            email: "billington@gmail.ru");

        database.DbContext.Clients.Add(client);
        await database.DbContext.SaveChangesAsync();

        // Act
        var result = await service.GetByIdAsync(
            client.Id, CancellationToken.None);

        // Assert
        Assert.Equal(client.Id, result.Id);
        Assert.Equal("Bill", result.FullName);
        Assert.Equal("+799123456", result.Phone);
        Assert.Equal("billington@gmail.ru", result.Email);
    }

    [Fact]
    public async Task SearchAsync_SearchingByName_ReturnsMatchingClients()
    {
        // Arrange
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var service = new ClientService(database.DbContext);

        var client1 = new Client(
            fullname: "Bill Gates",
            phone: "+799123456",
            email: "billiGates@gmail.ru");

        var client2 = new Client(
            fullname: "Steve Jobs",
            phone: "+799123457",
            email: "SteveeWonder@gmail.ru");

        var client3 = new Client(
            fullname: "Bill Clinton",
            phone: "+799123458",
            email: "billingtonClinClin@gmail.ru");

        database.DbContext.Clients.Add(client1);
        database.DbContext.Clients.Add(client2);
        database.DbContext.Clients.Add(client3);
        await database.DbContext.SaveChangesAsync();

        // Act
        var result = await service.SearchAsync("Bill", 1, 10, CancellationToken.None);

        //Asssert
        Assert.Collection(
            result.Items,
            client => Assert.Equal("Bill Clinton", client.FullName),
            client => Assert.Equal("Bill Gates", client.FullName));
    }

    [Fact]
    public async Task SearchAsync_SearchingByPhone_ReturnsMatchingClients()
    {
        // Arrange
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var service = new ClientService(database.DbContext);

        var client1 = new Client(
            fullname: "Bill Gates",
            phone: "+799123456",
            email: "billiGates@gmail.ru");

        var client2 = new Client(
            fullname: "Steve Jobs",
            phone: "+799123457",
            email: "SteveeWonder@gmail.ru");

        var client3 = new Client(
            fullname: "Bill Clinton",
            phone: "+799123458",
            email: "billingtonClinClin@gmail.ru");

        database.DbContext.Clients.Add(client1);
        database.DbContext.Clients.Add(client2);
        database.DbContext.Clients.Add(client3);
        await database.DbContext.SaveChangesAsync();

        // Act
        var result = await service.SearchAsync("123457", 1, 10, CancellationToken.None);

        //Asssert
        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal("Steve Jobs", Assert.Single(result.Items).FullName);
    }

    [Fact]
    public async Task SearchAsync_WhenNoClientsMatch_ReturnsEmptyResult()
    {
        // Arrange
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var service = new ClientService(database.DbContext);

        var client = new Client(
            fullname: "Bill Gates",
            phone: "+799123456",
            email: "billiGates@gmail.ru");

        database.DbContext.Clients.Add(client);
        await database.DbContext.SaveChangesAsync();

        // Act
        var result = await service.SearchAsync("Steve Jobs", 1, 10, CancellationToken.None);

        //Asssert
        Assert.Equal(0, result.TotalCount);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task UpdateAsync_WhenRequestIsValid_UpdatesClient()
    {
        // Arrange
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var service = new ClientService(database.DbContext);

        var client = new Client(
            fullname: "Bill Gates",
            phone: "+799123456",
            email: "billiGates@gmail.ru");

        database.DbContext.Clients.Add(client);
        await database.DbContext.SaveChangesAsync();

        var request = new UpdateClientRequest("Steve Jobs", "+799123457", "SteveeWonder@gmail.ru");
        
        //Act
        var result = await service.UpdateAsync(client.Id, request, CancellationToken.None);

        //Assert
        var updatedClient = await database.DbContext.Clients
            .AsNoTracking()
            .SingleAsync(c => c.Id  == client.Id);

        Assert.Equal("Steve Jobs", result.FullName);
        Assert.Equal("+799123457", result.Phone);
        Assert.Equal("SteveeWonder@gmail.ru", result.Email);

        Assert.Equal("Steve Jobs", updatedClient.FullName);
        Assert.Equal("+799123457", updatedClient.Phone);
        Assert.Equal("SteveeWonder@gmail.ru", updatedClient.Email);
    }

    [Fact]
    public async Task UpdateAsync_WhenClientDoesNotExist_ThrowsNotFoundException()
    {
        //Arrange
        await using var database =
             await SqliteTestDatabase.CreateAsync();

        var service = new ClientService(database.DbContext);

        var request = new UpdateClientRequest("Steve Jobs", "+799123457", "SteveeWonder@gmail.ru");

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => service.UpdateAsync(999, request, CancellationToken.None));
    }
}
