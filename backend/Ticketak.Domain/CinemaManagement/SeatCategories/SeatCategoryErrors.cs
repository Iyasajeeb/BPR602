using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.SeatCategories;

public static class SeatCategoryErrors
{
    public static Error NameRequired =>
        Error.Validation(
            "SeatCategory.NameRequired",
            "Seat category name is required.");

    public static Error AlreadyInactive =>
        Error.Conflict(
            "SeatCategory.AlreadyInactive",
            "Seat category is already inactive.");

    public static Error AlreadyActive =>
        Error.Conflict(
            "SeatCategory.AlreadyActive",
            "Seat category is already active.");

    public static Error CannotModifyInactive =>
        Error.Conflict(
            "SeatCategory.CannotModifyInactive",
            "An inactive seat category cannot be modified.");
}