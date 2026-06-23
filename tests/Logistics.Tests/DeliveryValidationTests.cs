using Logistics.Application.Common.Auditing;
using Logistics.Application.Features.Shipments.Commands.UploadDeliveryEvidence;
using Logistics.Application.Features.Shipments.Dtos;
using Logistics.Domain.Enums;
using Xunit;

namespace Logistics.Tests;

public sealed class DeliveryValidationTests
{
    [Fact]
    public async Task UploadDeliveryEvidence_WhenValidationApproved_MarksShipmentDeliveredAndAuditsValidation()
    {
        var driverUserId = Guid.NewGuid();
        var driver = TestData.Driver(userId: driverUserId);
        var shipment = TestData.Shipment();
        var vehicle = TestData.Vehicle();
        var route = TestData.Route();
        shipment.Assign(driver, vehicle, route);
        shipment.StartTransit();

        var shipmentRepository = new FakeShipmentRepository();
        shipmentRepository.Seed(shipment);
        var driverRepository = new FakeDriverRepository();
        driverRepository.Seed(driver);
        var validationService = new FakeValidationService
        {
            Result = new DeliveryEvidenceValidationResult(
                DeliveryEvidenceValidationStatus.Approved,
                "Maria Receiver",
                "CC123",
                shipment.TrackingNumber,
                "Looks valid")
        };
        var auditLogger = new FakeAuditLogger();
        var handler = new UploadDeliveryEvidenceCommandHandler(
            shipmentRepository,
            driverRepository,
            validationService,
            auditLogger);

        var result = await handler.Handle(
            new UploadDeliveryEvidenceCommand(
                shipment.Id,
                driverUserId,
                "https://example.com/evidence.jpg",
                new DateTimeOffset(2026, 6, 23, 10, 0, 0, TimeSpan.Zero),
                4.7110m,
                -74.0721m,
                "Delivered"),
            CancellationToken.None);

        Assert.Equal(DeliveryEvidenceValidationStatus.Approved, result.Status);
        Assert.Equal(ShipmentStatus.Delivered, shipment.Status);
        Assert.NotNull(shipment.DeliveredAt);
        Assert.Single(shipment.DeliveryEvidence);
        Assert.Equal(1, shipmentRepository.SaveChangesCalls);

        var auditEntry = Assert.Single(auditLogger.Entries);
        Assert.Equal(driverUserId, auditEntry.UserId);
        Assert.Equal(AuditActions.DeliveryValidationCompleted, auditEntry.Action);
    }

    [Fact]
    public async Task UploadDeliveryEvidence_WhenResponsibleUserIsNotAssignedDriver_ThrowsUnauthorized()
    {
        var assignedDriver = TestData.Driver();
        var otherDriver = TestData.Driver();
        var shipment = TestData.Shipment();
        shipment.Assign(assignedDriver, TestData.Vehicle(), TestData.Route());
        shipment.StartTransit();

        var shipmentRepository = new FakeShipmentRepository();
        shipmentRepository.Seed(shipment);
        var driverRepository = new FakeDriverRepository();
        driverRepository.Seed(otherDriver);
        var handler = new UploadDeliveryEvidenceCommandHandler(
            shipmentRepository,
            driverRepository,
            new FakeValidationService(),
            new FakeAuditLogger());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => handler.Handle(
            new UploadDeliveryEvidenceCommand(
                shipment.Id,
                otherDriver.UserId,
                "https://example.com/evidence.jpg",
                DateTimeOffset.UtcNow,
                4.7110m,
                -74.0721m,
                null),
            CancellationToken.None));
    }
}
