namespace Logistics.Domain.Exceptions;

public sealed class OverlappingShipmentException : DomainException
{
    public OverlappingShipmentException(Guid driverId, Guid shipmentId)
        : base($"Driver '{driverId}' already has an active shipment that overlaps with shipment '{shipmentId}'.")
    {
        DriverId = driverId;
        ShipmentId = shipmentId;
    }

    public Guid DriverId { get; }

    public Guid ShipmentId { get; }
}
