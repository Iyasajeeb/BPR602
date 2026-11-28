
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.MovieCatalog.Genres;

public sealed class Genre : AggregateRoot
{
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    private Genre() { }

    private Genre(string name, string? description)
    {
        Name = name;
        Description = description;
        IsActive = true;
    }

    public static Result<Genre> Create(
        string name,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result<Genre>.Failure(GenreErrors.NameRequired);

        return Result<Genre>.Success(
            new Genre(name.Trim(), Normalize(description)));
    }

    public Result UpdateDetails(string name, string? description)
    {
        if (!IsActive)
            return Result.Failure(GenreErrors.AlreadyInactive);

        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure(GenreErrors.NameRequired);

        Name = name.Trim();
        Description = Normalize(description);

        return Result.Success();
    }

    public Result Activate()
    {
        if (IsActive)
            return Result.Failure(GenreErrors.AlreadyActive);

        IsActive = true;
        return Result.Success();
    }

    public Result Deactivate()
    {
        if (!IsActive)
            return Result.Failure(GenreErrors.AlreadyInactive);

        IsActive = false;
        return Result.Success();
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
