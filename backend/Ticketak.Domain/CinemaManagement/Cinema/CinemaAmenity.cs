using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.CinemaManagement.Cinema;

public sealed class CinemaAmenity : Entity
{
    public Guid CinemaId { get; private set; }

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    private CinemaAmenity()
    {
        // For EF Core
    }

    internal CinemaAmenity(
        Guid cinemaId,
        string name,
        string? description)
    {
        CinemaId = cinemaId;
        Name = name;
        Description = description;
    }

    internal void Update(
        string name,
        string? description)
    {
        Name = name;
        Description = description;
    }
}