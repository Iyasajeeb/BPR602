using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.MovieCatalog.Genres;

public static class GenreErrors
{
    public static readonly Error NameRequired =
        Error.Validation(
            "Genre.NameRequired",
            "Genre name is required.");

    public static readonly Error AlreadyAssigned =
        Error.Conflict(
            "Genre.AlreadyAssigned",
            "This genre is already assigned to the movie.");

    public static readonly Error NotAssigned =
        Error.NotFound(
            "Genre.NotAssigned",
            "This genre is not assigned to the movie.");

    public static readonly Error Inactive =
        Error.Conflict(
            "Genre.Inactive",
            "An inactive genre cannot be assigned to a movie.");

    public static readonly Error AlreadyInactive =
        Error.Conflict("Genre.AlreadyInactive", "Genre is already inactive.");

    public static readonly Error AlreadyActive =
        Error.Conflict("Genre.AlreadyActive", "Genre is already active.");
}