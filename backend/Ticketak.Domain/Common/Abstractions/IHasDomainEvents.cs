using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.Common.Abstractions;

public interface IHasDomainEvents
{
    IReadOnlyCollection<DomainEvent> DomainEvents { get; }

    void ClearDomainEvents();
}