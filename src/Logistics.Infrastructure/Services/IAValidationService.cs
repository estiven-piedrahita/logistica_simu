using Logistics.Application.Common.Contracts;
using Logistics.Application.Features.Shipments.Dtos;
using Logistics.Domain.Enums;

namespace Logistics.Infrastructure.Services;

public sealed class SimulatedIAValidationService : IAValidationService
{
    public Task<DeliveryEvidenceValidationResult> ValidateDeliveryEvidenceAsync(
        DeliveryEvidenceValidationRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedImage = request.ImageUrl.ToLowerInvariant();
        var extractedTrackingNumber = normalizedImage.Contains("mismatch", StringComparison.Ordinal)
            ? $"MISMATCH-{request.ExpectedTrackingNumber}"
            : request.ExpectedTrackingNumber;

        var status = normalizedImage switch
        {
            var value when value.Contains("reject", StringComparison.Ordinal) => DeliveryEvidenceValidationStatus.Rejected,
            var value when value.Contains("review", StringComparison.Ordinal) => DeliveryEvidenceValidationStatus.PendingReview,
            var value when extractedTrackingNumber != request.ExpectedTrackingNumber => DeliveryEvidenceValidationStatus.PendingReview,
            _ => DeliveryEvidenceValidationStatus.Approved
        };

        var result = new DeliveryEvidenceValidationResult(
            status,
            "Simulated Receiver",
            $"ID-{Math.Abs(request.ResponsibleUserId.GetHashCode())}",
            extractedTrackingNumber,
            $"Simulated IA validation result from image '{request.ImageUrl}'.");

        return Task.FromResult(result);
    }
}
