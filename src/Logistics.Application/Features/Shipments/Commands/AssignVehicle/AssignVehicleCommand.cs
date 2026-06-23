using Logistics.Application.Features.Shipments.Dtos;
using MediatR;

namespace Logistics.Application.Features.Shipments.Commands.AssignVehicle;

public sealed record AssignVehicleCommand(
    Guid ShipmentId,
    Guid VehicleId) : IRequest<ShipmentDto>;
