using AutoService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using AutoService.Application.Abstractions;

using System;
using System.Collections.Generic;
using System.Text;

namespace AutoService.Infrastructure.Persistence;
public class AutoServiceDbContext : DbContext, IAppDbContext
{
    public AutoServiceDbContext(DbContextOptions<AutoServiceDbContext> options) 
        : base(options) { }
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Car> Cars => Set<Car>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AutoServiceDbContext).Assembly);
    }
}
