using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.MovieCatalog;

public sealed class MovieLanguage : AggregateRoot
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public bool IsActive { get; private set; }

    private MovieLanguage() { }

    private MovieLanguage(string code, string name)
    {
        Code = code;
        Name = name;
        IsActive = true;
    }

    public static Result<MovieLanguage> Create(string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Result<MovieLanguage>.Failure(MovieLanguageErrors.CodeRequired);

        code = code.Trim();

        if (code.Length != 3 || !code.All(char.IsAsciiLetter))
            return Result<MovieLanguage>.Failure(MovieLanguageErrors.InvalidCode);

        if (string.IsNullOrWhiteSpace(name))
            return Result<MovieLanguage>.Failure(MovieLanguageErrors.NameRequired);

        return Result<MovieLanguage>.Success(
            new MovieLanguage(code.ToLowerInvariant(), name.Trim()));
    }

    public Result UpdateDetails(string code, string name)
    {
        if (!IsActive)
            return Result.Failure(MovieLanguageErrors.AlreadyInactive);

        if (string.IsNullOrWhiteSpace(code))
            return Result.Failure(MovieLanguageErrors.CodeRequired);

        code = code.Trim();

        if (code.Length != 3 || !code.All(char.IsAsciiLetter))
            return Result.Failure(MovieLanguageErrors.InvalidCode);

        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure(MovieLanguageErrors.NameRequired);

        Code = code.ToLowerInvariant();
        Name = name.Trim();

        return Result.Success();
    }

    public Result Activate()
    {
        if (IsActive)
            return Result.Failure(MovieLanguageErrors.AlreadyActive);

        IsActive = true;
        return Result.Success();
    }

    public Result Deactivate()
    {
        if (!IsActive)
            return Result.Failure(MovieLanguageErrors.AlreadyInactive);

        IsActive = false;
        return Result.Success();
    }
}
