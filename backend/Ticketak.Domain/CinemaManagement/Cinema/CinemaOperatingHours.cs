using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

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

    internal static Result<CinemaOperatingHours> Create(
        Guid cinemaId,
        System.DayOfWeek dayOfWeek,
        TimeOnly opensAt,
        TimeOnly closesAt,
        bool isClosed)
    {
        if (!Enum.IsDefined(dayOfWeek))
            return Result<CinemaOperatingHours>.Failure(
                CinemaErrors.InvalidOperatingHours);

        if (!isClosed && closesAt <= opensAt)
            return Result<CinemaOperatingHours>.Failure(
                CinemaErrors.InvalidOperatingHours);

        if (isClosed)
        {
            opensAt = TimeOnly.MinValue;
            closesAt = TimeOnly.MinValue;
        }

        return Result<CinemaOperatingHours>.Success(
            new CinemaOperatingHours(
                cinemaId,
                dayOfWeek,
                opensAt,
                closesAt,
                isClosed));
    }
    internal Result Update(
    TimeOnly opensAt,
    TimeOnly closesAt,
    bool isClosed)
    {
        if (!Enum.IsDefined(DayOfWeek))
            return Result.Failure(CinemaErrors.InvalidOperatingHours);

        if (!isClosed && closesAt <= opensAt)
            return Result.Failure(CinemaErrors.InvalidOperatingHours);

        OpensAt = isClosed ? TimeOnly.MinValue : opensAt;
        ClosesAt = isClosed ? TimeOnly.MinValue : closesAt;
        IsClosed = isClosed;

        return Result.Success();
    }
}