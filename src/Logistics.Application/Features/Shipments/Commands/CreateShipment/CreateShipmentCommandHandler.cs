using Logistics.Application.Common.Contracts;
using Logistics.Application.Common.Auditing;
using Logistics.Application.Features.Shipments.Dtos;
using Logistics.Domain.Entities;
using Logistics.Domain.ValueObjects;
using MediatR;

namespace Logistics.Application.Features.Shipments.Commands.CreateShipment;

public sealed class CreateShipmentCommandHandler : IRequestHandler<CreateShipmentCommand, ShipmentDto>
{
    private readonly IShipmentRepository _shipmentRepository;
    private readonly IAuditLogger _auditLogger;

    public CreateShipmentCommandHandler(
        IShipmentRepository shipmentRepository,
        IAuditLogger auditLogger)
    {
        _shipmentRepository = shipmentRepository;
        _auditLogger = auditLogger;
    }

    public async Task<ShipmentDto> Handle(CreateShipmentCommand request, CancellationToken cancellationToken)
    {
        var shipment = new Shipment(
            Guid.NewGuid(),
            request.CustomerId,
            GenerateTrackingNumber(),
            ShipmentMapper.ToValueObject(request.Origin),
            ShipmentMapper.ToValueObject(request.Destination),
            new DateRange(request.DeliveryWindowStart, request.DeliveryWindowEnd),
            request.WeightKg);

        await _shipmentRepository.AddAsync(shipment, cancellationToken);
        await _auditLogger.LogAsync(
            request.CustomerId,
            AuditActions.ShipmentCreated,
            new
            {
                shipmentId = shipment.Id,
                shipment.TrackingNumber,
                shipment.CustomerId,
                shipment.Status,
                deliveryWindowStart = shipment.DeliveryWindow.Start,
                deliveryWindowEnd = shipment.DeliveryWindow.End,
                shipment.WeightKg
            },
            cancellationToken);
        await _shipmentRepository.SaveChangesAsync(cancellationToken);

        return ShipmentMapper.ToDto(shipment);
    }

    private static string GenerateTrackingNumber()
    {
        return $"SHP-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..32].ToUpperInvariant();
    }
}
