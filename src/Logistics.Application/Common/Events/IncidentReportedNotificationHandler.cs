using Logistics.Application.Common.Contracts;
using Logistics.Domain.Events;
using MediatR;

namespace Logistics.Application.Common.Events;

public sealed class IncidentReportedNotificationHandler : INotificationHandler<DomainEventNotification<IncidentReported>>
{
    private readonly INotificationService _notificationService;

    public IncidentReportedNotificationHandler(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task Handle(DomainEventNotification<IncidentReported> notification, CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        await _notificationService.SendEmailAsync(
            "operations@logistics.local",
            "Incident reported",
            $"Incident {domainEvent.IncidentId} reported for shipment {domainEvent.ShipmentId}: {domainEvent.Type} / {domainEvent.Severity}.",
            cancellationToken);
    }
}
