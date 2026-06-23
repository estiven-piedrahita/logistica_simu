using Logistics.Domain.Common;

namespace Logistics.Domain.Events;

public sealed record ShipmentAssigned(
    Guid ShipmentId,
    Guid DriverId,
    Guid VehicleId,
    Guid RouteId,
    DateTimeOffset OccurredAt) : IDomainEvent;
