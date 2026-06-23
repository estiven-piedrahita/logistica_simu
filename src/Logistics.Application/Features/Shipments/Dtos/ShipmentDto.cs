using Logistics.Domain.Enums;

namespace Logistics.Application.Features.Shipments.Dtos;

public sealed record ShipmentDto(
    Guid Id,
    Guid CustomerId,
    string TrackingNumber,
    AddressDto Origin,
    AddressDto Destination,
    DateTimeOffset DeliveryWindowStart,
    DateTimeOffset DeliveryWindowEnd,
    decimal WeightKg,
    ShipmentStatus Status,
    Guid? DriverId,
    Guid? VehicleId,
    Guid? RouteId);
