using Logistics.Application.Features.Shipments.Dtos;

namespace Logistics.Application.Common.Contracts;

public interface IAValidationService
{
    Task<DeliveryEvidenceValidationResult> ValidateDeliveryEvidenceAsync(
        DeliveryEvidenceValidationRequest request,
        CancellationToken cancellationToken = default);
}
