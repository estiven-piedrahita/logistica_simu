using Logistics.Application.Features.Shipments.Dtos;
using MediatR;

namespace Logistics.Application.Features.Shipments.Commands.UploadDeliveryEvidence;

public sealed record UploadDeliveryEvidenceCommand(
    Guid ShipmentId,
    Guid ResponsibleUserId,
    string ImageUrl,
    DateTimeOffset CapturedAt,
    decimal Latitude,
    decimal Longitude,
    string? Notes) : IRequest<DeliveryEvidenceValidationDto>;
