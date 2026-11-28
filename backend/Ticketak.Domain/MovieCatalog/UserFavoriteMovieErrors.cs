
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.MovieCatalog;

public static class UserFavoriteMovieErrors
{
    public static readonly Error UserRequired =
        Error.Validation(
            "UserFavoriteMovie.UserRequired",
            "User ID is required.");

    public static readonly Error MovieRequired =
        Error.Validation(
            "UserFavoriteMovie.MovieRequired",
            "Movie ID is required.");

    public static readonly Error AlreadyExists =
        Error.Conflict(
            "UserFavoriteMovie.AlreadyExists",
            "This movie is already in the user's favorites.");

    public static readonly Error NotFound =
        Error.NotFound(
            "UserFavoriteMovie.NotFound",
            "The favorite movie was not found.");
}
