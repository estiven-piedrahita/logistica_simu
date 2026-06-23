using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public sealed class DriverConfiguration : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> builder)
    {
        builder.ToTable("Drivers");
        builder.HasKey(driver => driver.Id);

        builder.Property(driver => driver.UserId).IsRequired();
        builder.Property(driver => driver.LicenseNumber).HasMaxLength(64).IsRequired();
        builder.Property(driver => driver.IsActive).IsRequired();

        builder.HasMany(driver => driver.Shipments)
            .WithOne()
            .HasForeignKey(shipment => shipment.DriverId);

        builder.HasIndex(driver => driver.UserId).IsUnique();
    }
}
