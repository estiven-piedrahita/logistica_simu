using Logistics.Application.Common.Contracts;
using Logistics.Domain.Events;
using MediatR;

namespace Logistics.Application.Common.Events;

public sealed class ShipmentAssignedNotificationHandler : INotificationHandler<DomainEventNotification<ShipmentAssigned>>
{
    private readonly INotificationService _notificationService;

    public ShipmentAssignedNotificationHandler(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task Handle(DomainEventNotification<ShipmentAssigned> notification, CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        await _notificationService.SendInAppAsync(
            domainEvent.DriverId,
            "Shipment assigned",
            $"Shipment {domainEvent.ShipmentId} was assigned to you.",
            cancellationToken);
    }
}
