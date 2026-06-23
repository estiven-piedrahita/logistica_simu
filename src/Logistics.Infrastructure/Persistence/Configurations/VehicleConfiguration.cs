using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public sealed class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicles");
        builder.HasKey(vehicle => vehicle.Id);

        builder.OwnsOne(vehicle => vehicle.LicensePlate, owned =>
        {
            owned.Property(plate => plate.Value)
                .HasColumnName("LicensePlate")
                .HasMaxLength(32)
                .IsRequired();
        });

        builder.Property(vehicle => vehicle.CapacityKg).HasPrecision(12, 2);
        builder.Property(vehicle => vehicle.IsActive).IsRequired();
    }
}
