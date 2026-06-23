using Logistics.Domain.Common;

namespace Logistics.Domain.Events;

public sealed record DeliveryCompleted(
    Guid ShipmentId,
    Guid CustomerId,
    string TrackingNumber,
    DateTimeOffset DeliveredAt,
    DateTimeOffset OccurredAt) : IDomainEvent;
