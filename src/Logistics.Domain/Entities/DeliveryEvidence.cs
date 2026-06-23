using Logistics.Domain.Common;
using Logistics.Domain.Enums;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Entities;

public sealed class DeliveryEvidence : Entity
{
    private DeliveryEvidence()
    {
        FileUrl = string.Empty;
        Location = null!;
    }

    public DeliveryEvidence(
        Guid id,
        Guid shipmentId,
        Guid responsibleUserId,
        string fileUrl,
        GeoPoint location,
        DateTimeOffset capturedAt,
        string? notes = null)
        : base(id)
    {
        if (shipmentId == Guid.Empty)
        {
            throw new ArgumentException("Shipment id cannot be empty.", nameof(shipmentId));
        }

        if (responsibleUserId == Guid.Empty)
        {
            throw new ArgumentException("Responsible user id cannot be empty.", nameof(responsibleUserId));
        }

        if (string.IsNullOrWhiteSpace(fileUrl))
        {
            throw new ArgumentException("Evidence file URL cannot be empty.", nameof(fileUrl));
        }

        ShipmentId = shipmentId;
        ResponsibleUserId = responsibleUserId;
        FileUrl = fileUrl.Trim();
        Location = location;
        CapturedAt = capturedAt;
        Notes = notes?.Trim();
    }

    public Guid ShipmentId { get; private set; }

    public Guid ResponsibleUserId { get; private set; }

    public string FileUrl { get; private set; }

    public GeoPoint Location { get; private set; }

    public DateTimeOffset CapturedAt { get; private set; }

    public string? Notes { get; private set; }

    public DeliveryEvidenceValidationStatus? ValidationStatus { get; private set; }

    public string? ReceiverName { get; private set; }

    public string? IdentificationNumber { get; private set; }

    public string? ExtractedTrackingNumber { get; private set; }

    public string? ValidationNotes { get; private set; }

    public DateTimeOffset? ValidatedAt { get; private set; }

    public void ApplyValidation(
        DeliveryEvidenceValidationStatus status,
        string? receiverName,
        string? identificationNumber,
        string? extractedTrackingNumber,
        string? validationNotes,
        DateTimeOffset validatedAt)
    {
        ValidationStatus = status;
        ReceiverName = receiverName?.Trim();
        IdentificationNumber = identificationNumber?.Trim();
        ExtractedTrackingNumber = extractedTrackingNumber?.Trim();
        ValidationNotes = validationNotes?.Trim();
        ValidatedAt = validatedAt;
    }
}
