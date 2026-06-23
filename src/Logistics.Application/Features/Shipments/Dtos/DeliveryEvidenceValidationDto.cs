using Logistics.Domain.Enums;

namespace Logistics.Application.Features.Shipments.Dtos;

public sealed record DeliveryEvidenceValidationDto(
    Guid EvidenceId,
    Guid ShipmentId,
    DeliveryEvidenceValidationStatus Status,
    string? ReceiverName,
    string? IdentificationNumber,
    string? TrackingNumber,
    string? Notes);
