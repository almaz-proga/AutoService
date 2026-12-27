using System;
using System.Collections.Generic;
using System.Text;
using AutoService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace AutoService.Infrastructure.Persistence.Configurations;

internal class CarConfiguration: IEntityTypeConfiguration<Car>
{

    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Make).HasMaxLength(50);
        builder.Property(c => c.Model).HasMaxLength(50);
        builder.Property(c => c.Vin).HasMaxLength(17);
        builder.Property(c => c.LicensePlate).HasMaxLength(15);

        builder.HasIndex(c => c.Vin).IsUnique();
        builder.HasIndex(c => c.LicensePlate);

        builder.HasOne(c => c.Client)
            .WithMany(c => c.Cars)
            .HasForeignKey(c => c.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
    
}
