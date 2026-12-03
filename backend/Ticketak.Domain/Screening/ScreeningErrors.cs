
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Screening;

public static class ScreeningErrors
{
    public static readonly Error CinemaMovieRunRequired =
        Error.Validation(
            "Screening.CinemaMovieRunRequired",
            "Cinema movie run ID is required.");

    public static readonly Error CinemaRequired =
        Error.Validation(
            "Screening.CinemaRequired",
            "Cinema ID is required.");

    public static readonly Error HallRequired =
        Error.Validation(
            "Screening.HallRequired",
            "Hall ID is required.");

    public static readonly Error HallLayoutRequired =
        Error.Validation(
            "Screening.HallLayoutRequired",
            "Hall layout ID is required.");

    public static readonly Error InvalidTimeRange =
        Error.Validation(
            "Screening.InvalidTimeRange",
            "Screening end time must be after its start time.");

    public static readonly Error InvalidMovieDuration =
        Error.Validation(
            "Screening.InvalidMovieDuration",
            "Movie duration snapshot must be greater than zero.");

    public static readonly Error InvalidPreparationInterval =
        Error.Validation(
            "Screening.InvalidPreparationInterval",
            "Preparation interval cannot be negative.");

    public static readonly Error AlreadyCancelled =
        Error.Conflict(
            "Screening.AlreadyCancelled",
            "Screening is already cancelled.");

    public static readonly Error AlreadyStarted =
        Error.Conflict(
            "Screening.AlreadyStarted",
            "Screening has already started.");

    public static readonly Error CannotStart =
        Error.Conflict(
            "Screening.CannotStart",
            "Only a scheduled screening can be started.");

    public static readonly Error CannotComplete =
        Error.Conflict(
            "Screening.CannotComplete",
            "Only an in-progress screening can be completed.");

    public static readonly Error CannotCancelCompleted =
        Error.Conflict(
            "Screening.CannotCancelCompleted",
            "A completed screening cannot be cancelled.");

    public static readonly Error LanguageRequired =
        Error.Validation("Screening.LanguageRequired", "Language ID is required.");

    public static readonly Error LanguageAlreadyAdded =
        Error.Conflict("Screening.LanguageAlreadyAdded", "This subtitle language is already added.");

    public static readonly Error LanguageNotFound =
        Error.NotFound("Screening.LanguageNotFound", "This subtitle language was not found.");

    public static readonly Error HallFeatureRequired =
        Error.Validation("Screening.HallFeatureRequired", "Hall feature ID is required.");

    public static readonly Error FeatureAlreadyAdded =
        Error.Conflict("Screening.FeatureAlreadyAdded", "This feature is already added.");

    public static readonly Error FeatureNotFound =
        Error.NotFound("Screening.FeatureNotFound", "This feature was not found.");

    public static readonly Error SeatCategoryRequired =
        Error.Validation("Screening.SeatCategoryRequired", "Seat category ID is required.");

   public static readonly Error PriceNotFound =
        Error.NotFound("Screening.PriceNotFound", "The screening price was not found.");

    public static readonly Error InvalidPrice =
        Error.Validation("Screening.InvalidPrice", "Price must be greater than zero.");

    public static readonly Error CannotModifyConfiguration =
        Error.Conflict("Screening.CannotModifyConfiguration", "Only scheduled screenings can have their configuration modified.");
    public static readonly Error InvalidChangeReason =
    Error.Validation(
        "Screening.InvalidChangeReason",
        "A reason is required when changing a screening.");

    public static readonly Error InvalidChangedByUser =
        Error.Validation(
            "Screening.InvalidChangedByUser",
            "Changed by user ID cannot be empty.");

    public static readonly Error CannotModifyFinishedScreening =
        Error.Conflict(
            "Screening.CannotModifyFinishedScreening",
            "Only scheduled screenings can be modified.");

    public static readonly Error InvalidChangeTimestamp =
    Error.Validation(
        "Screening.InvalidChangeTimestamp",
        "The change timestamp cannot be earlier than the screening creation or the latest recorded change.");
    public static readonly Error NoChangesDetected =
    Error.Validation(
        "Screening.NoChangesDetected",
        "The new screening configuration is identical to the current configuration.");
    public static readonly Error CannotCancelInProgress =
    Error.Conflict(
        "Screening.CannotCancelInProgress",
        "An in-progress screening cannot be cancelled.");
}
