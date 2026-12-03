
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Screening.CinemaMovieRun;

public static class CinemaMovieRunErrors
{
    public static readonly Error CinemaMovieRequired =
        Error.Validation("CinemaMovieRun.CinemaMovieRequired", "Cinema movie ID is required.");

    public static readonly Error InvalidDateRange =
        Error.Validation("CinemaMovieRun.InvalidDateRange", "Planned end date cannot be before start date.");

    public static readonly Error InvalidActualEndDate =
        Error.Validation("CinemaMovieRun.InvalidActualEndDate", "Actual end date cannot be before start date.");

    public static readonly Error AlreadyActive =
        Error.Conflict("CinemaMovieRun.AlreadyActive", "The movie run is already active.");

    public static readonly Error AlreadyCompleted =
        Error.Conflict("CinemaMovieRun.AlreadyCompleted", "The movie run is already completed.");

    public static readonly Error AlreadyCancelled =
        Error.Conflict("CinemaMovieRun.AlreadyCancelled", "The movie run is already cancelled.");

    public static readonly Error CannotModifyFinishedRun =
        Error.Conflict("CinemaMovieRun.CannotModifyFinishedRun", "A completed or cancelled run cannot be modified.");

    public static readonly Error CannotCompleteCancelledRun =
        Error.Conflict("CinemaMovieRun.CannotCompleteCancelledRun", "A cancelled run cannot be completed.");
    public static readonly Error CannotComplete =
    Error.Conflict("CinemaMovieRun.CannotComplete","Only an active movie run can be completed.");
}
