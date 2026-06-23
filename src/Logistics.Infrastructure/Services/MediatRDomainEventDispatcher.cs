using Logistics.Application.Common.Contracts;
using Logistics.Application.Common.Events;
using Logistics.Domain.Common;
using MediatR;

namespace Logistics.Infrastructure.Services;

public sealed class MediatRDomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IPublisher _publisher;

    public MediatRDomainEventDispatcher(IPublisher publisher)
    {
        _publisher = publisher;
    }

    public async Task DispatchAsync(IReadOnlyCollection<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in domainEvents)
        {
            var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
            var notification = Activator.CreateInstance(notificationType, domainEvent)
                ?? throw new InvalidOperationException("Could not create domain event notification.");

            await _publisher.Publish(notification, cancellationToken);
        }
    }
}
