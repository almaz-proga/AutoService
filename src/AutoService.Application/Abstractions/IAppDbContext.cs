using System;
using System.Collections.Generic;
using System.Text;
using AutoService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Client> Clients { get; }
    DbSet<Car> Cars { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

}

