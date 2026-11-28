
using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.Identity.Events;

public sealed record UserRegisteredEvent : DomainEvent
{
    public Guid UserId { get; }

    public UserRegisteredEvent(Guid userId)
    {
        UserId = userId;
    }
}
