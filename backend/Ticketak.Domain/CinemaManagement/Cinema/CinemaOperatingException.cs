using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.CinemaManagement.Cinema;

public sealed class CinemaOperatingException : Entity
{
    public Guid CinemaId { get; private set; }

    public DateOnly Date { get; private set; }

    public TimeOnly? OpensAt { get; private set; }

    public TimeOnly? ClosesAt { get; private set; }

    public bool IsClosed { get; private set; }

    public string? Reason { get; private set; }

    private CinemaOperatingException()
    {
        // For EF Core
    }

    private CinemaOperatingException(
        Guid cinemaId,
        DateOnly date,
        TimeOnly? opensAt,
        TimeOnly? closesAt,
        bool isClosed,
        string? reason)
    {
        CinemaId = cinemaId;
        Date = date;
        OpensAt = opensAt;
        ClosesAt = closesAt;
        IsClosed = isClosed;
        Reason = reason;
    }

    internal static CinemaOperatingException CreateClosed(
        Guid cinemaId,
        DateOnly date,
        string? reason)
    {
        return new CinemaOperatingException(
            cinemaId,
            date,
            null,
            null,
            true,
            Normalize(reason));
    }

    internal static CinemaOperatingException CreateCustomHours(
        Guid cinemaId,
        DateOnly date,
        TimeOnly opensAt,
        TimeOnly closesAt,
        string? reason)
    {
        return new CinemaOperatingException(
            cinemaId,
            date,
            opensAt,
            closesAt,
            false,
            Normalize(reason));
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}