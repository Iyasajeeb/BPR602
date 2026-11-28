
using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.Screening.Events;

public sealed record ScreeningCancelledEvent(
    Guid ScreeningId,
    Guid CinemaMovieRunId) : DomainEvent;
