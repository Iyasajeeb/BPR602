using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.CinemaManagement.Cinema;

public sealed class CinemaOperatingHours : Entity
{
    public Guid CinemaId { get; private set; }

    public System.DayOfWeek DayOfWeek { get; private set; }

    public TimeOnly OpensAt { get; private set; }

    public TimeOnly ClosesAt { get; private set; }

    public bool IsClosed { get; private set; }

    private CinemaOperatingHours()
    {
        // For EF Core
    }

    private CinemaOperatingHours(
        Guid cinemaId,
        System.DayOfWeek dayOfWeek,
        TimeOnly opensAt,
        TimeOnly closesAt,
        bool isClosed)
    {
        CinemaId = cinemaId;
        DayOfWeek = dayOfWeek;
        OpensAt = opensAt;
        ClosesAt = closesAt;
        IsClosed = isClosed;
    }

    internal static CinemaOperatingHours Create(
        Guid cinemaId,
        System.DayOfWeek dayOfWeek,
        TimeOnly opensAt,
        TimeOnly closesAt,
        bool isClosed)
    {
        return new CinemaOperatingHours(
            cinemaId,
            dayOfWeek,
            opensAt,
            closesAt,
            isClosed);
    }
}