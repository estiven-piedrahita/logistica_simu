using Logistics.Application.Common.Contracts;
using Logistics.Domain.Events;
using MediatR;

namespace Logistics.Application.Common.Events;

public sealed class ShipmentCreatedNotificationHandler : INotificationHandler<DomainEventNotification<ShipmentCreated>>
{
    private readonly INotificationService _notificationService;

    public ShipmentCreatedNotificationHandler(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task Handle(DomainEventNotification<ShipmentCreated> notification, CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        await _notificationService.SendInAppAsync(
            domainEvent.CustomerId,
            "Shipment created",
            $"Shipment {domainEvent.TrackingNumber} was created.",
            cancellationToken);
    }
}
