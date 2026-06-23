using Logistics.Domain.Common;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Entities;

public sealed class Route : Entity
{
    private Route()
    {
        Origin = null!;
        Destination = null!;
        EstimatedWindow = null!;
    }

    public Route(
        Guid id,
        Address origin,
        Address destination,
        DateRange estimatedWindow,
        decimal estimatedDistanceKm)
        : base(id)
    {
        if (estimatedDistanceKm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(estimatedDistanceKm), "Estimated distance must be greater than zero.");
        }

        Origin = origin;
        Destination = destination;
        EstimatedWindow = estimatedWindow;
        EstimatedDistanceKm = estimatedDistanceKm;
        IsActive = true;
    }

    public Address Origin { get; private set; }

    public Address Destination { get; private set; }

    public DateRange EstimatedWindow { get; private set; }

    public decimal EstimatedDistanceKm { get; private set; }

    public DateTimeOffset? LastRecalculatedAt { get; private set; }

    public Guid? LastIncidentId { get; private set; }

    public bool IsActive { get; private set; }

    public void Recalculate(
        decimal estimatedDistanceKm,
        DateRange estimatedWindow,
        Guid incidentId,
        DateTimeOffset recalculatedAt)
    {
        if (incidentId == Guid.Empty)
        {
            throw new ArgumentException("Incident id cannot be empty.", nameof(incidentId));
        }

        if (estimatedDistanceKm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(estimatedDistanceKm), "Estimated distance must be greater than zero.");
        }

        EstimatedDistanceKm = estimatedDistanceKm;
        EstimatedWindow = estimatedWindow;
        LastIncidentId = incidentId;
        LastRecalculatedAt = recalculatedAt;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
