using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public sealed class DeliveryEvidenceConfiguration : IEntityTypeConfiguration<DeliveryEvidence>
{
    public void Configure(EntityTypeBuilder<DeliveryEvidence> builder)
    {
        builder.ToTable("DeliveryEvidence");
        builder.HasKey(evidence => evidence.Id);

        builder.Property(evidence => evidence.ResponsibleUserId).IsRequired();
        builder.Property(evidence => evidence.FileUrl).HasMaxLength(2048).IsRequired();
        builder.Property(evidence => evidence.Notes).HasMaxLength(1000);
        builder.Property(evidence => evidence.ValidationStatus).HasConversion<string>().HasMaxLength(32);
        builder.Property(evidence => evidence.ReceiverName).HasMaxLength(200);
        builder.Property(evidence => evidence.IdentificationNumber).HasMaxLength(100);
        builder.Property(evidence => evidence.ExtractedTrackingNumber).HasMaxLength(64);
        builder.Property(evidence => evidence.ValidationNotes).HasMaxLength(1000);
        builder.OwnsOne(evidence => evidence.Location);
    }
}
