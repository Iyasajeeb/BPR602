
using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.Screening.Events;

public sealed record ScreeningScheduledEvent(
    Guid ScreeningId,
    Guid CinemaMovieRunId,
    Guid HallId,
    DateTimeOffset StartsAtUtc) : DomainEvent;
