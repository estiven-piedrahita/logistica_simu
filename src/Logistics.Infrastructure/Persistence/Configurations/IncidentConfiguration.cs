using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public sealed class IncidentConfiguration : IEntityTypeConfiguration<Incident>
{
    public void Configure(EntityTypeBuilder<Incident> builder)
    {
        builder.ToTable("Incidents");
        builder.HasKey(incident => incident.Id);

        builder.Property(incident => incident.Type).HasConversion<string>().HasMaxLength(64);
        builder.Property(incident => incident.Description).HasMaxLength(2000).IsRequired();
        builder.Property(incident => incident.Severity).HasConversion<string>().HasMaxLength(32);
        builder.Property(incident => incident.Status).HasConversion<string>().HasMaxLength(32);
    }
}
