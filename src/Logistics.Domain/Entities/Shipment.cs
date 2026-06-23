using Logistics.Domain.Common;
using Logistics.Domain.Enums;
using Logistics.Domain.Events;
using Logistics.Domain.Exceptions;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Entities;

public sealed class Shipment : Entity
{
    private readonly List<DeliveryEvidence> _deliveryEvidence = [];
    private readonly List<Incident> _incidents = [];

    private Shipment()
    {
        TrackingNumber = string.Empty;
        Origin = null!;
        Destination = null!;
        DeliveryWindow = null!;
    }

    public Shipment(
        Guid id,
        Guid customerId,
        string trackingNumber,
        Address origin,
        Address destination,
        DateRange deliveryWindow,
        decimal weightKg)
        : base(id)
    {
        if (string.IsNullOrWhiteSpace(trackingNumber))
        {
            throw new ArgumentException("Tracking number cannot be empty.", nameof(trackingNumber));
        }

        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("Customer id cannot be empty.", nameof(customerId));
        }

        if (weightKg <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Shipment weight must be greater than zero.");
        }

        CustomerId = customerId;
        TrackingNumber = trackingNumber.Trim();
        Origin = origin;
        Destination = destination;
        DeliveryWindow = deliveryWindow;
        WeightKg = weightKg;
        Status = ShipmentStatus.Created;

        AddDomainEvent(new ShipmentCreated(Id, CustomerId, TrackingNumber, DateTimeOffset.UtcNow));
    }

    public string TrackingNumber { get; private set; }

    public Guid CustomerId { get; private set; }

    public Address Origin { get; private set; }

    public Address Destination { get; private set; }

    public DateRange DeliveryWindow { get; private set; }

    public decimal WeightKg { get; private set; }

    public ShipmentStatus Status { get; private set; }

    public Guid? DriverId { get; private set; }

    public Guid? VehicleId { get; private set; }

    public Guid? RouteId { get; private set; }

    public DateTimeOffset? DeliveredAt { get; private set; }

    public DateTimeOffset? CancelledAt { get; private set; }

    public IReadOnlyCollection<DeliveryEvidence> DeliveryEvidence => _deliveryEvidence.AsReadOnly();

    public IReadOnlyCollection<Incident> Incidents => _incidents.AsReadOnly();

    public void Assign(Driver driver, Vehicle vehicle, Route route)
    {
        AssignDriver(driver, route);
        AssignVehicle(vehicle);
    }

    public void AssignDriver(Driver driver, Route route)
    {
        ValidateDriverAssignment(driver, route);

        DriverId = driver.Id;
        RouteId = route.Id;
        driver.TrackAssignedShipment(this);

        MarkAssignedIfComplete();
    }

    public void AssignVehicle(Vehicle vehicle)
    {
        ValidateVehicleAssignment(vehicle);

        VehicleId = vehicle.Id;
        MarkAssignedIfComplete();
    }

    public void StartTransit()
    {
        if (Status != ShipmentStatus.Assigned)
        {
            throw new InvalidShipmentStateException("Only assigned shipments can start transit.");
        }

        Status = ShipmentStatus.InTransit;
    }

    public void MarkDelivered(DeliveryEvidence evidence, DateTimeOffset deliveredAt)
    {
        if (Status != ShipmentStatus.InTransit)
        {
            throw new InvalidShipmentStateException("Only shipments in transit can be delivered.");
        }

        _deliveryEvidence.Add(evidence);
        DeliveredAt = deliveredAt;
        Status = ShipmentStatus.Delivered;

        AddDomainEvent(new DeliveryCompleted(Id, CustomerId, TrackingNumber, deliveredAt, DateTimeOffset.UtcNow));
    }

    public void UploadDeliveryEvidence(DeliveryEvidence evidence, DateTimeOffset processedAt)
    {
        if (Status != ShipmentStatus.InTransit)
        {
            throw new InvalidShipmentStateException("Only shipments in transit can receive delivery evidence.");
        }

        _deliveryEvidence.Add(evidence);

        Status = evidence.ValidationStatus switch
        {
            DeliveryEvidenceValidationStatus.Approved => ShipmentStatus.Delivered,
            DeliveryEvidenceValidationStatus.PendingReview => ShipmentStatus.PendingReview,
            DeliveryEvidenceValidationStatus.Rejected => ShipmentStatus.InTransit,
            _ => ShipmentStatus.PendingReview
        };

        if (Status == ShipmentStatus.Delivered)
        {
            DeliveredAt = processedAt;
            AddDomainEvent(new DeliveryCompleted(Id, CustomerId, TrackingNumber, processedAt, DateTimeOffset.UtcNow));
        }
    }

    public void MarkPendingReview(Incident incident)
    {
        if (Status is ShipmentStatus.Delivered or ShipmentStatus.Cancelled)
        {
            throw new InvalidShipmentStateException("Delivered or cancelled shipments cannot be marked as pending review.");
        }

        _incidents.Add(incident);
        Status = ShipmentStatus.PendingReview;

        AddDomainEvent(new IncidentReported(
            incident.Id,
            Id,
            incident.Type,
            incident.Severity,
            incident.Description,
            DateTimeOffset.UtcNow));
    }

    public void Cancel(DateTimeOffset cancelledAt)
    {
        if (Status is ShipmentStatus.Delivered or ShipmentStatus.Cancelled)
        {
            throw new InvalidShipmentStateException("Delivered or cancelled shipments cannot be cancelled.");
        }

        CancelledAt = cancelledAt;
        Status = ShipmentStatus.Cancelled;
    }

    public bool HasActiveAssignment()
    {
        return DriverId.HasValue && Status is not (ShipmentStatus.Delivered or ShipmentStatus.Cancelled);
    }

    private void ValidateDriverAssignment(Driver driver, Route route)
    {
        if (Status is not (ShipmentStatus.Created or ShipmentStatus.PendingReview))
        {
            throw new InvalidShipmentAssignmentException($"Shipment '{Id}' cannot be assigned to a driver while in status '{Status}'.");
        }

        if (!driver.IsActive)
        {
            throw new InvalidShipmentAssignmentException($"Driver '{driver.Id}' is not active.");
        }

        if (!route.IsActive)
        {
            throw new InvalidShipmentAssignmentException($"Route '{route.Id}' is not active.");
        }

        if (route.Origin != Origin || route.Destination != Destination)
        {
            throw new InvalidShipmentAssignmentException($"Route '{route.Id}' does not match shipment '{Id}' origin and destination.");
        }

        if (!route.EstimatedWindow.Overlaps(DeliveryWindow))
        {
            throw new InvalidShipmentAssignmentException($"Route '{route.Id}' does not overlap shipment '{Id}' delivery window.");
        }

        if (!driver.IsAvailableFor(DeliveryWindow))
        {
            throw new OverlappingShipmentException(driver.Id, Id);
        }
    }

    private void ValidateVehicleAssignment(Vehicle vehicle)
    {
        if (Status is not (ShipmentStatus.Created or ShipmentStatus.PendingReview or ShipmentStatus.Assigned))
        {
            throw new InvalidShipmentAssignmentException($"Shipment '{Id}' cannot be assigned to a vehicle while in status '{Status}'.");
        }

        if (!vehicle.IsActive)
        {
            throw new InvalidShipmentAssignmentException($"Vehicle '{vehicle.Id}' is not active.");
        }

        if (WeightKg > vehicle.CapacityKg)
        {
            throw new InvalidShipmentAssignmentException($"Shipment '{Id}' exceeds vehicle '{vehicle.Id}' capacity.");
        }
    }

    private void MarkAssignedIfComplete()
    {
        if (Status != ShipmentStatus.Assigned && DriverId.HasValue && VehicleId.HasValue && RouteId.HasValue)
        {
            Status = ShipmentStatus.Assigned;
            AddDomainEvent(new ShipmentAssigned(
                Id,
                DriverId.Value,
                VehicleId.Value,
                RouteId.Value,
                DateTimeOffset.UtcNow));
        }
    }
}
