using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.Screening.Events;

public sealed record ScreeningRescheduledEvent(
    Guid ScreeningId,
    Guid CinemaMovieRunId,
    Guid OldHallId,
    Guid NewHallId,
    DateTimeOffset StartsAtUtc,
    DateTimeOffset EndsAtUtc) : DomainEvent;