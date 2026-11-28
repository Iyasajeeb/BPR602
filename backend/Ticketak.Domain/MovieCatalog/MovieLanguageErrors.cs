
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.MovieCatalog;

public static class MovieLanguageErrors
{
    public static readonly Error CodeRequired =
        Error.Validation("MovieLanguage.CodeRequired", "Language code is required.");

    public static readonly Error InvalidCode =
        Error.Validation("MovieLanguage.InvalidCode", "Language code must contain exactly three ASCII letters.");

    public static readonly Error NameRequired =
        Error.Validation("MovieLanguage.NameRequired", "Language name is required.");

    public static readonly Error AlreadyInactive =
        Error.Conflict("MovieLanguage.AlreadyInactive", "Language is already inactive.");

    public static readonly Error AlreadyActive =
        Error.Conflict("MovieLanguage.AlreadyActive", "Language is already active.");
}
