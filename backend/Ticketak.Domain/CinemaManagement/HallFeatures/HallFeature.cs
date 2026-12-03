using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.HallFeatures;

public sealed class HallFeature : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    private HallFeature()
    {
    }

    private HallFeature(string name, string? description)
    {
        Name = name;
        Description = description;
        IsActive = true;
    }

    public static Result<HallFeature> Create(
        string name,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<HallFeature>.Failure(
                HallFeatureErrors.NameRequired);
        }

        return Result<HallFeature>.Success(
            new HallFeature(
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
                HallFeatureErrors.CannotModifyInactive);
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure(
                HallFeatureErrors.NameRequired);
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
                HallFeatureErrors.AlreadyActive);
        }

        IsActive = true;
        return Result.Success();
    }

    public Result Deactivate()
    {
        if (!IsActive)
        {
            return Result.Failure(
                HallFeatureErrors.AlreadyInactive);
        }

        IsActive = false;
        return Result.Success();
    }

    private static string? NormalizeDescription(string? description)
        => string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
}