using Logistics.Domain.Common;

namespace Logistics.Domain.Events;

public sealed record ShipmentCreated(
    Guid ShipmentId,
    Guid CustomerId,
    string TrackingNumber,
    DateTimeOffset OccurredAt) : IDomainEvent;
