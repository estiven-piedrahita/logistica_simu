using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public sealed class RouteConfiguration : IEntityTypeConfiguration<Route>
{
    public void Configure(EntityTypeBuilder<Route> builder)
    {
        builder.ToTable("Routes");
        builder.HasKey(route => route.Id);

        builder.OwnsOne(route => route.Origin);
        builder.OwnsOne(route => route.Destination);
        builder.OwnsOne(route => route.EstimatedWindow);

        builder.Property(route => route.EstimatedDistanceKm).HasPrecision(12, 2);
        builder.Property(route => route.LastRecalculatedAt);
        builder.Property(route => route.LastIncidentId);
        builder.Property(route => route.IsActive).IsRequired();
    }
}
