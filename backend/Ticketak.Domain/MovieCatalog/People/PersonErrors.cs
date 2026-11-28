
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.MovieCatalog.People;

public static class PersonErrors
{
    public static readonly Error NameRequired =
        Error.Validation("Person.NameRequired", "Person name is required.");

    public static readonly Error AlreadyInactive =
        Error.Conflict("Person.AlreadyInactive", "Person is already inactive.");

    public static readonly Error AlreadyActive =
        Error.Conflict("Person.AlreadyActive", "Person is already active.");
}
