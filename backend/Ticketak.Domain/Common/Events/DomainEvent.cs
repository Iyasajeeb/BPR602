namespace Ticketak.Domain.Common.Events;

public abstract record DomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();

    public DateTimeOffset OccurredOnUtc { get; }

    protected DomainEvent()
    {
        OccurredOnUtc = DateTimeOffset.UtcNow;
    }
}