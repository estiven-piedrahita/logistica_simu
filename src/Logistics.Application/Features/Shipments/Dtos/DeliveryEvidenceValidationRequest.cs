namespace Logistics.Application.Features.Shipments.Dtos;

public sealed record DeliveryEvidenceValidationRequest(
    Guid ShipmentId,
    Guid ResponsibleUserId,
    string ImageUrl,
    DateTimeOffset CapturedAt,
    decimal Latitude,
    decimal Longitude,
    string ExpectedTrackingNumber);
