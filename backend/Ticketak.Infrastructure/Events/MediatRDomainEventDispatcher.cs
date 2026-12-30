using MediatR;
using Ticketak.Application.Abstractions.Events;
using Ticketak.Domain.Common.Events;

namespace Ticketak.Infrastructure.Events;

public sealed class MediatRDomainEventDispatcher(
    IPublisher publisher) : IDomainEventDispatcher
{
    public async Task DispatchAsync(
        IEnumerable<DomainEvent> domainEvents,
        CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in domainEvents)
        {
            await publisher.Publish(
                new DomainEventNotification(domainEvent),
                cancellationToken);
        }
    }
}