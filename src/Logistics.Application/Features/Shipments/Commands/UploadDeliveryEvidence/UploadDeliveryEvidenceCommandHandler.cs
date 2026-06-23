using Logistics.Application.Common.Contracts;
using Logistics.Application.Common.Auditing;
using Logistics.Application.Features.Shipments.Dtos;
using Logistics.Domain.Entities;
using Logistics.Domain.ValueObjects;
using MediatR;

namespace Logistics.Application.Features.Shipments.Commands.UploadDeliveryEvidence;

public sealed class UploadDeliveryEvidenceCommandHandler : IRequestHandler<UploadDeliveryEvidenceCommand, DeliveryEvidenceValidationDto>
{
    private readonly IShipmentRepository _shipmentRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly IAValidationService _validationService;
    private readonly IAuditLogger _auditLogger;

    public UploadDeliveryEvidenceCommandHandler(
        IShipmentRepository shipmentRepository,
        IDriverRepository driverRepository,
        IAValidationService validationService,
        IAuditLogger auditLogger)
    {
        _shipmentRepository = shipmentRepository;
        _driverRepository = driverRepository;
        _validationService = validationService;
        _auditLogger = auditLogger;
    }

    public async Task<DeliveryEvidenceValidationDto> Handle(UploadDeliveryEvidenceCommand request, CancellationToken cancellationToken)
    {
        var shipment = await _shipmentRepository.GetByIdAsync(request.ShipmentId, cancellationToken)
            ?? throw new InvalidOperationException("Shipment was not found.");
        var driver = await _driverRepository.GetByUserIdAsync(request.ResponsibleUserId, cancellationToken)
            ?? throw new InvalidOperationException("Responsible user is not a driver.");

        if (shipment.DriverId != driver.Id)
        {
            throw new UnauthorizedAccessException("Driver is not assigned to this shipment.");
        }

        var validation = await _validationService.ValidateDeliveryEvidenceAsync(
            new DeliveryEvidenceValidationRequest(
                shipment.Id,
                request.ResponsibleUserId,
                request.ImageUrl,
                request.CapturedAt,
                request.Latitude,
                request.Longitude,
                shipment.TrackingNumber),
            cancellationToken);

        var evidence = new DeliveryEvidence(
            Guid.NewGuid(),
            shipment.Id,
            request.ResponsibleUserId,
            request.ImageUrl,
            new GeoPoint(request.Latitude, request.Longitude),
            request.CapturedAt,
            request.Notes);

        evidence.ApplyValidation(
            validation.Status,
            validation.ReceiverName,
            validation.IdentificationNumber,
            validation.TrackingNumber,
            validation.Notes,
            DateTimeOffset.UtcNow);

        var previousStatus = shipment.Status;

        shipment.UploadDeliveryEvidence(evidence, DateTimeOffset.UtcNow);
        await _auditLogger.LogAsync(
            request.ResponsibleUserId,
            AuditActions.DeliveryValidationCompleted,
            new
            {
                shipmentId = shipment.Id,
                shipment.TrackingNumber,
                evidenceId = evidence.Id,
                validationStatus = validation.Status,
                validation.ReceiverName,
                identificationNumberPresent = !string.IsNullOrWhiteSpace(validation.IdentificationNumber),
                extractedTrackingNumber = validation.TrackingNumber,
                validationNotesPresent = !string.IsNullOrWhiteSpace(validation.Notes),
                previousShipmentStatus = previousStatus,
                currentShipmentStatus = shipment.Status,
                evidence.ValidatedAt
            },
            cancellationToken);
        await _shipmentRepository.SaveChangesAsync(cancellationToken);

        return new DeliveryEvidenceValidationDto(
            evidence.Id,
            shipment.Id,
            validation.Status,
            validation.ReceiverName,
            validation.IdentificationNumber,
            validation.TrackingNumber,
            validation.Notes);
    }
}
