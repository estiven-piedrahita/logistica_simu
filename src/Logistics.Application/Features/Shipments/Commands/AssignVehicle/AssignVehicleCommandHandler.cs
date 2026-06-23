using Logistics.Application.Common.Contracts;
using Logistics.Application.Features.Shipments.Dtos;
using MediatR;

namespace Logistics.Application.Features.Shipments.Commands.AssignVehicle;

public sealed class AssignVehicleCommandHandler : IRequestHandler<AssignVehicleCommand, ShipmentDto>
{
    private readonly IShipmentRepository _shipmentRepository;
    private readonly IVehicleRepository _vehicleRepository;

    public AssignVehicleCommandHandler(
        IShipmentRepository shipmentRepository,
        IVehicleRepository vehicleRepository)
    {
        _shipmentRepository = shipmentRepository;
        _vehicleRepository = vehicleRepository;
    }

    public async Task<ShipmentDto> Handle(AssignVehicleCommand request, CancellationToken cancellationToken)
    {
        var shipment = await _shipmentRepository.GetByIdAsync(request.ShipmentId, cancellationToken)
            ?? throw new InvalidOperationException("Shipment was not found.");
        var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken)
            ?? throw new InvalidOperationException("Vehicle was not found.");

        shipment.AssignVehicle(vehicle);
        await _shipmentRepository.SaveChangesAsync(cancellationToken);

        return ShipmentMapper.ToDto(shipment);
    }
}
