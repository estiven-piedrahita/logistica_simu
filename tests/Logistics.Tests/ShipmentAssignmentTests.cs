using Logistics.Domain.Enums;
using Xunit;

namespace Logistics.Tests;

public sealed class ShipmentAssignmentTests
{
    [Fact]
    public void AssignDriverAndVehicle_WhenValidAssignment_MarksShipmentAssigned()
    {
        var shipment = TestData.Shipment();
        var driver = TestData.Driver();
        var vehicle = TestData.Vehicle();
        var route = TestData.Route();

        shipment.AssignDriver(driver, route);
        shipment.AssignVehicle(vehicle);

        Assert.Equal(driver.Id, shipment.DriverId);
        Assert.Equal(vehicle.Id, shipment.VehicleId);
        Assert.Equal(route.Id, shipment.RouteId);
        Assert.Equal(ShipmentStatus.Assigned, shipment.Status);
    }
}
