using Logistics.Domain.Entities;
using Logistics.Domain.ValueObjects;

namespace Logistics.Tests;

internal static class TestData
{
    public static Address Origin => Address.Create("100 Origin St", "Bogota", "DC", "Colombia", "110111");

    public static Address Destination => Address.Create("200 Destination Ave", "Medellin", "ANT", "Colombia", "050001");

    public static DateRange DeliveryWindow => new(
        new DateTimeOffset(2026, 6, 23, 8, 0, 0, TimeSpan.Zero),
        new DateTimeOffset(2026, 6, 23, 12, 0, 0, TimeSpan.Zero));

    public static Shipment Shipment(Guid? id = null, Guid? customerId = null, decimal weightKg = 100)
    {
        return new Shipment(
            id ?? Guid.NewGuid(),
            customerId ?? Guid.NewGuid(),
            $"SHP-{Guid.NewGuid():N}"[..32].ToUpperInvariant(),
            Origin,
            Destination,
            DeliveryWindow,
            weightKg);
    }

    public static Driver Driver(Guid? id = null, Guid? userId = null)
    {
        return new Driver(id ?? Guid.NewGuid(), userId ?? Guid.NewGuid(), $"LIC-{Guid.NewGuid():N}"[..16]);
    }

    public static Vehicle Vehicle(Guid? id = null, decimal capacityKg = 1_000)
    {
        return new Vehicle(id ?? Guid.NewGuid(), LicensePlate.Create($"ABC{Random.Shared.Next(100, 999)}"), capacityKg);
    }

    public static Route Route(Guid? id = null)
    {
        return new Route(id ?? Guid.NewGuid(), Origin, Destination, DeliveryWindow, 42);
    }

    public static DeliveryEvidence Evidence(Guid shipmentId, Guid responsibleUserId)
    {
        return new DeliveryEvidence(
            Guid.NewGuid(),
            shipmentId,
            responsibleUserId,
            "https://example.com/evidence.jpg",
            new GeoPoint(4.7110m, -74.0721m),
            new DateTimeOffset(2026, 6, 23, 10, 0, 0, TimeSpan.Zero),
            "Delivered");
    }
}
