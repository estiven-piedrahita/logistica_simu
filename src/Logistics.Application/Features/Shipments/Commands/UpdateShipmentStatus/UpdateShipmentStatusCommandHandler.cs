using Logistics.Application.Common.Contracts;
using Logistics.Application.Common.Auditing;
using Logistics.Application.Features.Shipments.Dtos;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.ValueObjects;
using MediatR;

namespace Logistics.Application.Features.Shipments.Commands.UpdateShipmentStatus;

public sealed class UpdateShipmentStatusCommandHandler : IRequestHandler<UpdateShipmentStatusCommand, ShipmentDto>
{
    private readonly IShipmentRepository _shipmentRepository;
    private readonly IAuditLogger _auditLogger;

    public UpdateShipmentStatusCommandHandler(
        IShipmentRepository shipmentRepository,
        IAuditLogger auditLogger)
    {
        _shipmentRepository = shipmentRepository;
        _auditLogger = auditLogger;
    }

    public async Task<ShipmentDto> Handle(UpdateShipmentStatusCommand request, CancellationToken cancellationToken)
    {
        var shipment = await _shipmentRepository.GetByIdAsync(request.ShipmentId, cancellationToken)
            ?? throw new InvalidOperationException("Shipment was not found.");

        var previousStatus = shipment.Status;

        switch (request.Status)
        {
            case ShipmentStatus.InTransit:
                shipment.StartTransit();
                break;
            case ShipmentStatus.Delivered:
                shipment.MarkDelivered(CreateEvidence(request), DateTimeOffset.UtcNow);
                break;
            case ShipmentStatus.Cancelled:
                shipment.Cancel(DateTimeOffset.UtcNow);
                break;
            case ShipmentStatus.PendingReview:
                shipment.MarkPendingReview(CreateIncident(request, shipment.Id));
                break;
            default:
                throw new InvalidOperationException("Unsupported shipment status transition.");
        }

        await _auditLogger.LogAsync(
            request.ResponsibleUserId,
            AuditActions.ShipmentStatusChanged,
            new
            {
                shipmentId = shipment.Id,
                shipment.TrackingNumber,
                previousStatus,
                currentStatus = shipment.Status,
                requestedStatus = request.Status,
                shipment.DeliveredAt,
                shipment.CancelledAt
            },
            cancellationToken);
        await _shipmentRepository.SaveChangesAsync(cancellationToken);
        return ShipmentMapper.ToDto(shipment);
    }

    private static DeliveryEvidence CreateEvidence(UpdateShipmentStatusCommand request)
    {
        return new DeliveryEvidence(
            Guid.NewGuid(),
            request.ShipmentId,
            request.ResponsibleUserId,
            request.EvidenceFileUrl!,
            new GeoPoint(request.EvidenceLatitude!.Value, request.EvidenceLongitude!.Value),
            DateTimeOffset.UtcNow,
            request.EvidenceNotes);
    }

    private static Incident CreateIncident(UpdateShipmentStatusCommand request, Guid shipmentId)
    {
        return new Incident(
            Guid.NewGuid(),
            shipmentId,
            request.IncidentType!.Value,
            request.IncidentDescription!,
            request.IncidentSeverity!.Value,
            DateTimeOffset.UtcNow);
    }
}
