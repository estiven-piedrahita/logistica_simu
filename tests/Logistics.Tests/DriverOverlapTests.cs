using Logistics.Domain.Exceptions;
using Xunit;

namespace Logistics.Tests;

public sealed class DriverOverlapTests
{
    [Fact]
    public void AssignDriver_WhenDriverHasOverlappingActiveShipment_Throws()
    {
        var driver = TestData.Driver();
        var firstShipment = TestData.Shipment();
        var secondShipment = TestData.Shipment();
        var route = TestData.Route();

        firstShipment.AssignDriver(driver, route);

        var exception = Assert.Throws<OverlappingShipmentException>(
            () => secondShipment.AssignDriver(driver, route));

        Assert.Contains(driver.Id.ToString(), exception.Message, StringComparison.Ordinal);
        Assert.Contains(secondShipment.Id.ToString(), exception.Message, StringComparison.Ordinal);
    }
}
