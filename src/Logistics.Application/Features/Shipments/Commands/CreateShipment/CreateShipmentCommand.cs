using Logistics.Application.Features.Shipments.Dtos;
using MediatR;

namespace Logistics.Application.Features.Shipments.Commands.CreateShipment;

public sealed record CreateShipmentCommand(
    Guid CustomerId,
    AddressDto Origin,
    AddressDto Destination,
    DateTimeOffset DeliveryWindowStart,
    DateTimeOffset DeliveryWindowEnd,
    decimal WeightKg) : IRequest<ShipmentDto>;
