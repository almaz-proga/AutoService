using System;
using System.Collections.Generic;
using System.Text;

using AutoService.Application.Clients;
using AutoService.Application.Common;
using AutoService.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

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
}
