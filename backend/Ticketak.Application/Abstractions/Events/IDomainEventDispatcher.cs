using Ticketak.Domain.Common.Events;

namespace Ticketak.Application.Abstractions.Events;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(
        IEnumerable<DomainEvent> domainEvents,
        CancellationToken cancellationToken = default);
}