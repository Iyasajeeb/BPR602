
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.Tests.Common.Entities;

public class AggregateRootTests
{
    [Fact]
    public void RaiseDomainEvent_ShouldAddEvent()
    {
        var aggregate = new TestAggregate();

        aggregate.AddEvent();

        Assert.Single(aggregate.DomainEvents);
    }

    [Fact]
    public void ClearDomainEvents_ShouldRemoveAllEvents()
    {
        var aggregate = new TestAggregate();

        aggregate.AddEvent();
        aggregate.AddEvent();

        aggregate.ClearDomainEvents();

        Assert.Empty(aggregate.DomainEvents);
    }

    [Fact]
    public void DomainEvent_ShouldHaveUniqueId()
    {
        var first = new TestDomainEvent();
        var second = new TestDomainEvent();

        Assert.NotEqual(first.EventId, second.EventId);
    }

    [Fact]
    public void DomainEvent_ShouldHaveOccurrenceTimestamp()
    {
        var before = DateTimeOffset.UtcNow;

        var domainEvent = new TestDomainEvent();

        var after = DateTimeOffset.UtcNow;

        Assert.InRange(
            domainEvent.OccurredOnUtc,
            before,
            after);
    }

    private sealed class TestAggregate : AggregateRoot
    {
        public void AddEvent()
        {
            RaiseDomainEvent(new TestDomainEvent());
        }
    }

    private sealed record TestDomainEvent : DomainEvent;
}
