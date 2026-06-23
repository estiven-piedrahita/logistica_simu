using Logistics.Application.Features.Shipments.Dtos;
using MediatR;

namespace Logistics.Application.Features.Shipments.Commands.AssignDriver;

public sealed record AssignDriverCommand(
    Guid ShipmentId,
    Guid ResponsibleUserId,
    Guid DriverId,
    Guid RouteId) : IRequest<ShipmentDto>;
