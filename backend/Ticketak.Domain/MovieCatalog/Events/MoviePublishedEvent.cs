using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.MovieCatalog.Events;

public sealed record MoviePublishedEvent : DomainEvent
{
    public Guid MovieId { get; }

    public MoviePublishedEvent(Guid movieId)
    {
        MovieId = movieId;
    }
}