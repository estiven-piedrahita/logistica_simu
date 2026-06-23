using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public sealed class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("Shipments");
        builder.HasKey(shipment => shipment.Id);

        builder.Property(shipment => shipment.CustomerId).IsRequired();
        builder.Property(shipment => shipment.TrackingNumber).HasMaxLength(64).IsRequired();
        builder.Property(shipment => shipment.WeightKg).HasPrecision(12, 2);
        builder.Property(shipment => shipment.Status).HasConversion<string>().HasMaxLength(32);

        builder.OwnsOne(shipment => shipment.Origin);
        builder.OwnsOne(shipment => shipment.Destination);
        builder.OwnsOne(shipment => shipment.DeliveryWindow);

        builder.HasMany(shipment => shipment.DeliveryEvidence)
            .WithOne()
            .HasForeignKey(evidence => evidence.ShipmentId);

        builder.HasMany(shipment => shipment.Incidents)
            .WithOne()
            .HasForeignKey(incident => incident.ShipmentId);

        builder.HasOne<Vehicle>()
            .WithMany()
            .HasForeignKey(shipment => shipment.VehicleId);

        builder.HasOne<Route>()
            .WithMany()
            .HasForeignKey(shipment => shipment.RouteId);

        builder.HasIndex(shipment => shipment.CustomerId);
        builder.HasIndex(shipment => shipment.TrackingNumber).IsUnique();
    }
}
