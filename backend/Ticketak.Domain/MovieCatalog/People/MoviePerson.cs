using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.MovieCatalog.People;

public sealed class MoviePerson : Entity
{
    public Guid MovieId { get; private set; }

    public Guid PersonId { get; private set; }

    public MoviePersonRole Role { get; private set; }

    public string? CharacterName { get; private set; }

    public int? DisplayOrder { get; private set; }

    private MoviePerson()
    {
        // For EF Core
    }

    internal MoviePerson(
        Guid movieId,
        Guid personId,
        MoviePersonRole role,
        string? characterName,
        int? displayOrder)
    {
        MovieId = movieId;
        PersonId = personId;
        Role = role;
        CharacterName = Normalize(characterName);
        DisplayOrder = displayOrder;
    }

    internal void UpdateCredit(
    string? characterName,
    int displayOrder)
    {
        CharacterName = string.IsNullOrWhiteSpace(characterName)
            ? null
            : characterName.Trim();

        DisplayOrder = displayOrder;
    }
    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

}