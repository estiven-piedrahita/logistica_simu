using Logistics.Domain.Enums;

namespace Logistics.Application.Features.Shipments.Dtos;

public sealed record DeliveryEvidenceValidationResult(
    DeliveryEvidenceValidationStatus Status,
    string? ReceiverName,
    string? IdentificationNumber,
    string? TrackingNumber,
    string? Notes);
