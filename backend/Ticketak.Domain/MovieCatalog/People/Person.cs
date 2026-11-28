
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.MovieCatalog.People;

public sealed class Person : AggregateRoot
{
    public string Name { get; private set; } = null!;
    public string? Biography { get; private set; }
    public string? PhotoUrl { get; private set; }
    public bool IsActive { get; private set; }

    private Person() { }

    private Person(string name, string? biography, string? photoUrl)
    {
        Name = name;
        Biography = biography;
        PhotoUrl = photoUrl;
        IsActive = true;
    }

    public static Result<Person> Create(
        string name,
        string? biography = null,
        string? photoUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result<Person>.Failure(PersonErrors.NameRequired);

        return Result<Person>.Success(
            new Person(
                name.Trim(),
                Normalize(biography),
                Normalize(photoUrl)));
    }

    public Result UpdateDetails(
        string name,
        string? biography,
        string? photoUrl)
    {
        if (!IsActive)
            return Result.Failure(PersonErrors.AlreadyInactive);

        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure(PersonErrors.NameRequired);

        Name = name.Trim();
        Biography = Normalize(biography);
        PhotoUrl = Normalize(photoUrl);

        return Result.Success();
    }

    public Result Activate()
    {
        if (IsActive)
            return Result.Failure(PersonErrors.AlreadyActive);

        IsActive = true;
        return Result.Success();
    }

    public Result Deactivate()
    {
        if (!IsActive)
            return Result.Failure(PersonErrors.AlreadyInactive);

        IsActive = false;
        return Result.Success();
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
