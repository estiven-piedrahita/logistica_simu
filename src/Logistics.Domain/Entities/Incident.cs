using Logistics.Domain.Common;
using Logistics.Domain.Enums;

namespace Logistics.Domain.Entities;

public sealed class Incident : Entity
{
    private Incident()
    {
        Description = string.Empty;
    }

    public Incident(
        Guid id,
        Guid shipmentId,
        IncidentType type,
        string description,
        IncidentSeverity severity,
        DateTimeOffset reportedAt)
        : base(id)
    {
        if (shipmentId == Guid.Empty)
        {
            throw new ArgumentException("Shipment id cannot be empty.", nameof(shipmentId));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Incident description cannot be empty.", nameof(description));
        }

        ShipmentId = shipmentId;
        Type = type;
        Description = description.Trim();
        Severity = severity;
        ReportedAt = reportedAt;
        Status = IncidentStatus.Open;
    }

    public Guid ShipmentId { get; private set; }

    public IncidentType Type { get; private set; }

    public string Description { get; private set; }

    public IncidentSeverity Severity { get; private set; }

    public IncidentStatus Status { get; private set; }

    public DateTimeOffset ReportedAt { get; private set; }

    public DateTimeOffset? ResolvedAt { get; private set; }

    public void Resolve(DateTimeOffset resolvedAt)
    {
        Status = IncidentStatus.Resolved;
        ResolvedAt = resolvedAt;
    }

    public void Dismiss()
    {
        Status = IncidentStatus.Dismissed;
    }
}
