using System;
using System.Collections.Generic;
using System.Text;

using AutoService.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Tests.Infrastructure;

public sealed class SqliteTestDatabase : IAsyncDisposable
{
    private readonly SqliteConnection _connection;

    public AutoServiceDbContext DbContext { get; }

    public SqliteTestDatabase(
        SqliteConnection connection,
        AutoServiceDbContext dbContext)
    {
        _connection = connection;
        DbContext = dbContext;
    }

    public static async Task<SqliteTestDatabase> CreateAsync() 
    {
        var connection = new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AutoServiceDbContext>()
            .UseSqlite(connection)
            .Options;

        var dbContext = new AutoServiceDbContext(options);

        await dbContext.Database.EnsureCreatedAsync();

        return new SqliteTestDatabase(connection, dbContext);
    }

    public async ValueTask DisposeAsync()
    {
        await DbContext.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
