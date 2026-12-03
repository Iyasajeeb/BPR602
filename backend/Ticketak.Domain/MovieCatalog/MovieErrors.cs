using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.MovieCatalog;

public static class MovieErrors
{
    public static readonly Error TitleRequired =
        Error.Validation(
            "Movie.TitleRequired",
            "Movie title is required.");

    public static readonly Error SynopsisRequired =
        Error.Validation(
            "Movie.SynopsisRequired",
            "Movie synopsis is required.");

    public static readonly Error InvalidDuration =
        Error.Validation(
            "Movie.InvalidDuration",
            "Movie duration must be greater than zero.");

    public static readonly Error OriginalLanguageRequired =
        Error.Validation(
            "Movie.OriginalLanguageRequired",
            "A valid original language is required.");

    public static readonly Error InvalidAgeRating =
        Error.Validation(
            "Movie.InvalidAgeRating",
            "Movie age rating is invalid.");

    public static readonly Error AlreadyPublished =
        Error.Conflict(
            "Movie.AlreadyPublished",
            "The movie is already published.");
    public static readonly Error AlreadyArchived =
        Error.Conflict(
            "Movie.AlreadyArchived",
            "The movie is already archived.");

    public static readonly Error NotPublished =
        Error.Conflict(
            "Movie.NotPublished",
            "The movie must be published before this operation.");

    public static readonly Error Archived =
        Error.Conflict(
            "Movie.Archived",
            "An archived movie cannot be modified.");

    public static readonly Error InvalidStatus =
        Error.Conflict(
            "Movie.InvalidStatus",
            "The requested movie status transition is invalid.");

    public static readonly Error GenreIdRequired =
        Error.Validation("Movie.GenreIdRequired", "Genre ID is required.");

    public static readonly Error GenreAlreadyAssigned =
        Error.Conflict("Movie.GenreAlreadyAssigned", "This genre is already assigned to the movie.");

    public static readonly Error GenreNotAssigned =
        Error.NotFound("Movie.GenreNotAssigned", "This genre is not assigned to the movie.");

    public static readonly Error PersonIdRequired =
        Error.Validation("Movie.PersonIdRequired", "Person ID is required.");

    public static readonly Error InvalidPersonRole =
        Error.Validation("Movie.InvalidPersonRole", "Person role is invalid.");

    public static readonly Error PersonAlreadyAssigned =
        Error.Conflict("Movie.PersonAlreadyAssigned", "This person already has this role in the movie.");

    public static readonly Error PersonNotAssigned =
        Error.NotFound("Movie.PersonNotAssigned", "This person role is not assigned to the movie.");

    public static readonly Error InvalidDisplayOrder =
        Error.Validation("Movie.InvalidDisplayOrder", "Display order cannot be negative.");

}