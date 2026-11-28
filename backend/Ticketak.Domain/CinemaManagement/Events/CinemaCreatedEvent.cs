
using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.CinemaManagement.Events;

public sealed record CinemaCreatedEvent : DomainEvent
{
    public Guid CinemaId { get; }

    public CinemaCreatedEvent(Guid cinemaId)
    {
        CinemaId = cinemaId;
    }
}
