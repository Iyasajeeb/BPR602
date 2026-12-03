using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.SeatCategories;

public sealed class SeatCategory : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    private SeatCategory()
    {
    }

    private SeatCategory(
        string name,
        string? description)
    {
        Name = name;
        Description = description;
        IsActive = true;
    }

    public static Result<SeatCategory> Create(
        string name,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<SeatCategory>.Failure(
                SeatCategoryErrors.NameRequired);
        }

        return Result<SeatCategory>.Success(
            new SeatCategory(
                name.Trim(),
                NormalizeDescription(description)));
    }

    public Result UpdateDetails(
        string name,
        string? description)
    {
        if (!IsActive)
        {
            return Result.Failure(
                SeatCategoryErrors.CannotModifyInactive);
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure(
                SeatCategoryErrors.NameRequired);
        }

        Name = name.Trim();
        Description = NormalizeDescription(description);

        return Result.Success();
    }

    public Result Activate()
    {
        if (IsActive)
        {
            return Result.Failure(
                SeatCategoryErrors.AlreadyActive);
        }

        IsActive = true;

        return Result.Success();
    }

    public Result Deactivate()
    {
        if (!IsActive)
        {
            return Result.Failure(
                SeatCategoryErrors.AlreadyInactive);
        }

        IsActive = false;

        return Result.Success();
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
    }
}