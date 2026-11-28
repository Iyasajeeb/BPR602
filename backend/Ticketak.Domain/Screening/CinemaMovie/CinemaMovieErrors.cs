
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Screening.CinemaMovie;

public static class CinemaMovieErrors
{
    public static readonly Error CinemaRequired =
        Error.Validation("CinemaMovie.CinemaRequired", "Cinema ID is required.");

    public static readonly Error MovieRequired =
        Error.Validation("CinemaMovie.MovieRequired", "Movie ID is required.");

    public static readonly Error AlreadyActive =
        Error.Conflict("CinemaMovie.AlreadyActive", "This cinema movie is already active.");

    public static readonly Error AlreadyInactive =
        Error.Conflict("CinemaMovie.AlreadyInactive", "This cinema movie is already inactive.");
}
