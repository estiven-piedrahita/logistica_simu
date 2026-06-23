using Logistics.Domain.Common;
using Logistics.Domain.Enums;

namespace Logistics.Domain.Events;

public sealed record IncidentReported(
    Guid IncidentId,
    Guid ShipmentId,
    IncidentType Type,
    IncidentSeverity Severity,
    string Description,
    DateTimeOffset OccurredAt) : IDomainEvent;
