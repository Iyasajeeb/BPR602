
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.Halls;

public sealed class Hall : AggregateRoot
{
    private readonly List<Seat> _seats = [];
    private readonly List<HallLayout> _layouts = [];

    public Guid CinemaId { get; private set; }

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    public IReadOnlyCollection<HallLayout> Layouts =>
        _layouts.AsReadOnly();
    public HallLayout? CurrentLayout =>
        _layouts.SingleOrDefault(x => x.IsCurrent);
    public IReadOnlyCollection<Seat> Seats =>
        _seats.AsReadOnly();

    private Hall()
    {
        // For EF Core
    }

    private Hall(
        Guid cinemaId,
        string name,
        string? description)
    {
        CinemaId = cinemaId;
        Name = name;
        Description = description;
        IsActive = true;
    }

    public static Result<Hall> Create(
        Guid cinemaId,
        string name,
        string? description)
    {
        name = NormalizeRequired(name);

        if (cinemaId == Guid.Empty)
        {
            return Result<Hall>.Failure(
                HallErrors.CinemaRequired);
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<Hall>.Failure(
                HallErrors.NameRequired);
        }

        var hall = new Hall(
            cinemaId,
            name,
            NormalizeOptional(description));

        return Result<Hall>.Success(hall);
    }

    public Result<Seat> AddSeat(
        Guid seatCategoryId,
        string seatCode)
    {
        if (!IsActive)
        {
            return Result<Seat>.Failure(
                HallErrors.HallInactive);
        }

        var normalizedCode =
            seatCode?.Trim().ToUpperInvariant()
            ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalizedCode))
        {
            return Result<Seat>.Failure(
                SeatErrors.CodeRequired);
        }

        if (_seats.Any(x => x.SeatCode == normalizedCode))
        {
            return Result<Seat>.Failure(
                HallErrors.SeatAlreadyExists);
        }

        var seatResult = Seat.Create(
            seatCategoryId,
            normalizedCode);

        if (seatResult.IsFailure)
            return seatResult;

        var seat = seatResult.Value;

        _seats.Add(seat);

        return Result<Seat>.Success(seat);
    }

    public Result<HallLayout> CreateInitialLayout(
    int rowsCount,
    int columnsCount,
    DateTimeOffset createdAtUtc)
    {
        if (!IsActive)
        {
            return Result<HallLayout>.Failure(
                HallErrors.HallMustBeActive);
        }

        if (_layouts.Count > 0)
        {
            return Result<HallLayout>.Failure(
                HallErrors.LayoutAlreadyExists);
        }

        if (rowsCount <= 0 || columnsCount <= 0)
        {
            return Result<HallLayout>.Failure(
                HallLayoutErrors.InvalidDimensions);
        }

        var layout = new HallLayout(
            Id,
            null,
            HallLayoutVersion.First,
            rowsCount,
            columnsCount,
            createdAtUtc);

        _layouts.Add(layout);

        return Result<HallLayout>.Success(layout);
    }
    public Result<HallLayout> CreateNewLayout(
    int rowsCount,
    int columnsCount,
    DateTimeOffset createdAtUtc,
    Guid? templateId = null)
    {
        if (!IsActive)
        {
            return Result<HallLayout>.Failure(
                HallErrors.HallMustBeActive);
        }

        if (CurrentLayout is null)
        {
            return Result<HallLayout>.Failure(
                HallErrors.NoCurrentLayout);
        }

        if (rowsCount <= 0 || columnsCount <= 0)
        {
            return Result<HallLayout>.Failure(
                HallLayoutErrors.InvalidDimensions);
        }

        var latestVersion = _layouts
            .Max(x => x.Version.Value);

        var nextVersion = HallLayoutVersion.From(latestVersion).Next();

        CurrentLayout.MarkAsNotCurrent();

        var layout = new HallLayout(
            Id,
            templateId,
            nextVersion,
            rowsCount,
            columnsCount,
            createdAtUtc);

        _layouts.Add(layout);

        return Result<HallLayout>.Success(layout);
    }
    public Result LockLayout(Guid layoutId)
    {
        var layout = _layouts.SingleOrDefault(
            x => x.Id == layoutId);

        if (layout is null)
        {
            return Result.Failure(
                HallErrors.LayoutNotFound);
        }

        return layout.Lock();
    }
    public Result AddSeatToCurrentLayout(
    Guid seatId,
    string rowLabel,
    int columnNumber,
    decimal positionX,
    decimal positionY)
    {
        var layout = CurrentLayout;

        if (layout is null)
        {
            return Result.Failure(
                HallErrors.NoCurrentLayout);
        }

        var seat = FindSeat(seatId);

        if (seat is null)
        {
            return Result.Failure(
                HallErrors.SeatNotFound);
        }

        if (!seat.IsActive)
        {
            return Result.Failure(
                HallErrors.SeatInactive);
        }

        return layout.AddSeat(
            seatId,
            rowLabel,
            columnNumber,
            positionX,
            positionY);
    }
    public Result DeactivateSeat(Guid seatId)
    {
        var seat = FindSeat(seatId);

        if (seat is null)
        {
            return Result.Failure(
                HallErrors.SeatNotFound);
        }

        return seat.Deactivate();
    }

    public Result ChangeSeatCategory(
        Guid seatId,
        Guid newCategoryId)
    {
        var seat = FindSeat(seatId);

        if (seat is null)
        {
            return Result.Failure(
                HallErrors.SeatNotFound);
        }

        return seat.ChangeCategory(newCategoryId);
    }

    public Result Deactivate()
    {
        if (!IsActive)
        {
            return Result.Failure(
                HallErrors.AlreadyInactive);
        }

        IsActive = false;

        return Result.Success();
    }

    public Result Activate()
    {
        if (IsActive)
        {
            return Result.Failure(
                HallErrors.AlreadyActive);
        }

        IsActive = true;

        return Result.Success();
    }

    private Seat? FindSeat(Guid seatId)
    {
        return _seats.SingleOrDefault(x => x.Id == seatId);
    }

    private static string NormalizeRequired(string? value)
    {
        return value?.Trim() ?? string.Empty;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
