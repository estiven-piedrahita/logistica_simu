using Logistics.Domain.Common;
using Logistics.Domain.Exceptions;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Entities;

public sealed class Driver : Entity
{
    private readonly List<Shipment> _shipments = [];

    private Driver()
    {
        LicenseNumber = string.Empty;
    }

    public Driver(Guid id, Guid userId, string licenseNumber)
        : base(id)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id cannot be empty.", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(licenseNumber))
        {
            throw new ArgumentException("License number cannot be empty.", nameof(licenseNumber));
        }

        UserId = userId;
        LicenseNumber = licenseNumber.Trim();
        IsActive = true;
    }

    public Guid UserId { get; private set; }

    public string LicenseNumber { get; private set; }

    public bool IsActive { get; private set; }

    public IReadOnlyCollection<Shipment> Shipments => _shipments.AsReadOnly();

    public void AssignShipment(Shipment shipment, Vehicle vehicle, Route route)
    {
        if (!IsActive)
        {
            throw new InvalidShipmentAssignmentException($"Driver '{Id}' is not active.");
        }

        shipment.Assign(this, vehicle, route);
    }

    public bool IsAvailableFor(DateRange deliveryWindow)
    {
        return _shipments
            .Where(shipment => shipment.HasActiveAssignment())
            .All(shipment => !shipment.DeliveryWindow.Overlaps(deliveryWindow));
    }

    internal void TrackAssignedShipment(Shipment shipment)
    {
        if (!IsAvailableFor(shipment.DeliveryWindow))
        {
            throw new OverlappingShipmentException(Id, shipment.Id);
        }

        if (_shipments.All(existing => existing.Id != shipment.Id))
        {
            _shipments.Add(shipment);
        }
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
