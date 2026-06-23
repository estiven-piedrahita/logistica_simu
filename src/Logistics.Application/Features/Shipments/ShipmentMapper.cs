using Logistics.Application.Features.Shipments.Dtos;
using Logistics.Domain.Entities;
using Logistics.Domain.ValueObjects;

namespace Logistics.Application.Features.Shipments;

public static class ShipmentMapper
{
    public static ShipmentDto ToDto(Shipment shipment)
    {
        return new ShipmentDto(
            shipment.Id,
            shipment.CustomerId,
            shipment.TrackingNumber,
            ToDto(shipment.Origin),
            ToDto(shipment.Destination),
            shipment.DeliveryWindow.Start,
            shipment.DeliveryWindow.End,
            shipment.WeightKg,
            shipment.Status,
            shipment.DriverId,
            shipment.VehicleId,
            shipment.RouteId);
    }

    public static Address ToValueObject(AddressDto dto)
    {
        return Address.Create(dto.Line1, dto.City, dto.State, dto.Country, dto.PostalCode);
    }

    public static AddressDto ToDto(Address address)
    {
        return new AddressDto(address.Line1, address.City, address.State, address.Country, address.PostalCode);
    }
}
