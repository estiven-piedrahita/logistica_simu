using Logistics.Application.Common.Contracts;
using Logistics.Domain.Events;
using MediatR;

namespace Logistics.Application.Common.Events;

public sealed class DeliveryCompletedNotificationHandler : INotificationHandler<DomainEventNotification<DeliveryCompleted>>
{
    private readonly INotificationService _notificationService;

    public DeliveryCompletedNotificationHandler(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task Handle(DomainEventNotification<DeliveryCompleted> notification, CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        await _notificationService.SendInAppAsync(
            domainEvent.CustomerId,
            "Delivery completed",
            $"Shipment {domainEvent.TrackingNumber} was delivered.",
            cancellationToken);
    }
}
