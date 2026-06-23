using Logistics.Domain.Enums;
using Logistics.Domain.Exceptions;
using Xunit;

namespace Logistics.Tests;

public sealed class ShipmentStatusTransitionTests
{
    [Fact]
    public void StartTransit_WhenShipmentIsCreated_Throws()
    {
        var shipment = TestData.Shipment();

        Assert.Throws<InvalidShipmentStateException>(shipment.StartTransit);
    }

    [Fact]
    public void AssignedShipment_CanMoveToInTransitAndDelivered()
    {
        var driver = TestData.Driver();
        var shipment = TestData.Shipment();
        var vehicle = TestData.Vehicle();
        var route = TestData.Route();

        shipment.Assign(driver, vehicle, route);
        shipment.StartTransit();

        var deliveredAt = new DateTimeOffset(2026, 6, 23, 11, 0, 0, TimeSpan.Zero);
        shipment.MarkDelivered(TestData.Evidence(shipment.Id, driver.UserId), deliveredAt);

        Assert.Equal(ShipmentStatus.Delivered, shipment.Status);
        Assert.Equal(deliveredAt, shipment.DeliveredAt);
    }

    [Fact]
    public void Cancel_WhenShipmentIsActive_MarksShipmentCancelled()
    {
        var shipment = TestData.Shipment();
        var cancelledAt = new DateTimeOffset(2026, 6, 23, 9, 0, 0, TimeSpan.Zero);

        shipment.Cancel(cancelledAt);

        Assert.Equal(ShipmentStatus.Cancelled, shipment.Status);
        Assert.Equal(cancelledAt, shipment.CancelledAt);
    }
}
