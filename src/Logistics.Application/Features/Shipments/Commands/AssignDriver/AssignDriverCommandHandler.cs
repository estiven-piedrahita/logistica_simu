using Logistics.Application.Common.Auditing;
using Logistics.Application.Common.Contracts;
using Logistics.Application.Features.Shipments.Dtos;
using MediatR;

namespace Logistics.Application.Features.Shipments.Commands.AssignDriver;

public sealed class AssignDriverCommandHandler : IRequestHandler<AssignDriverCommand, ShipmentDto>
{
    private readonly IShipmentRepository _shipmentRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly IRouteRepository _routeRepository;
    private readonly IAuditLogger _auditLogger;

    public AssignDriverCommandHandler(
        IShipmentRepository shipmentRepository,
        IDriverRepository driverRepository,
        IRouteRepository routeRepository,
        IAuditLogger auditLogger)
    {
        _shipmentRepository = shipmentRepository;
        _driverRepository = driverRepository;
        _routeRepository = routeRepository;
        _auditLogger = auditLogger;
    }

    public async Task<ShipmentDto> Handle(AssignDriverCommand request, CancellationToken cancellationToken)
    {
        var shipment = await _shipmentRepository.GetByIdAsync(request.ShipmentId, cancellationToken)
            ?? throw new InvalidOperationException("Shipment was not found.");
        var driver = await _driverRepository.GetByIdWithActiveShipmentsAsync(request.DriverId, cancellationToken)
            ?? throw new InvalidOperationException("Driver was not found.");
        var route = await _routeRepository.GetByIdAsync(request.RouteId, cancellationToken)
            ?? throw new InvalidOperationException("Route was not found.");

        var previousDriverId = shipment.DriverId;
        var previousRouteId = shipment.RouteId;
        var previousStatus = shipment.Status;

        shipment.AssignDriver(driver, route);
        await _auditLogger.LogAsync(
            request.ResponsibleUserId,
            AuditActions.DriverAssigned,
            new
            {
                shipmentId = shipment.Id,
                shipment.TrackingNumber,
                previousDriverId,
                assignedDriverId = shipment.DriverId,
                previousRouteId,
                assignedRouteId = shipment.RouteId,
                previousStatus,
                currentStatus = shipment.Status
            },
            cancellationToken);
        await _shipmentRepository.SaveChangesAsync(cancellationToken);

        return ShipmentMapper.ToDto(shipment);
    }
}
