using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.Halls.HallLayouts;

public sealed class HallLayout : Entity
{
    private readonly List<HallLayoutSeat> _seats = [];

    public Guid HallId { get; private set; }

    public Guid? TemplateId { get; private set; }

    public HallLayoutVersion Version { get; private set; }

    public int RowsCount { get; private set; }

    public int ColumnsCount { get; private set; }

    public bool IsCurrent { get; private set; }

    public bool IsLocked { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public IReadOnlyCollection<HallLayoutSeat> Seats =>
        _seats.AsReadOnly();

    private HallLayout()
    {
        // For EF Core
    }

    internal HallLayout(
        Guid hallId,
        Guid? templateId,
        HallLayoutVersion version,
        int rowsCount,
        int columnsCount,
        DateTimeOffset createdAtUtc)
    {
        HallId = hallId;
        TemplateId = templateId;
        Version = version;
        RowsCount = rowsCount;
        ColumnsCount = columnsCount;
        CreatedAtUtc = createdAtUtc.ToUniversalTime();
        IsCurrent = true;
    }

    internal Result AddSeat(
        Guid seatId,
        string rowLabel,
        int columnNumber,
        decimal positionX,
        decimal positionY)
    {
        if (IsLocked)
            return Result.Failure(HallLayoutErrors.LayoutLocked);

        var rowNumber = GetRowNumber(rowLabel);

        if (seatId == Guid.Empty ||
            string.IsNullOrWhiteSpace(rowLabel) ||
            rowNumber <= 0 ||
            rowNumber > RowsCount ||
            columnNumber <= 0 ||
            columnNumber > ColumnsCount ||
            !IsValidCoordinate(positionX) ||
            !IsValidCoordinate(positionY))
        {
            return Result.Failure(
                HallLayoutErrors.InvalidSeatPosition);
        }

        if (_seats.Any(x => x.SeatId == seatId))
        {
            return Result.Failure(
                HallLayoutErrors.SeatAlreadyAssigned);
        }

        if (_seats.Any(x =>
                (string.Equals(
                    x.RowLabel,
                    rowLabel,
                    StringComparison.OrdinalIgnoreCase) &&
                 x.ColumnNumber == columnNumber) ||
                (x.PositionX == positionX &&
                 x.PositionY == positionY)))
        {
            return Result.Failure(
                HallLayoutErrors.PositionAlreadyOccupied);
        }

        _seats.Add(
            new HallLayoutSeat(
                seatId,
                rowLabel,
                columnNumber,
                positionX,
                positionY));

        return Result.Success();
    }

    internal Result RemoveSeat(Guid seatId)
    {
        if (IsLocked)
            return Result.Failure(HallLayoutErrors.LayoutLocked);

        var layoutSeat = _seats.SingleOrDefault(
            x => x.SeatId == seatId);

        if (layoutSeat is null)
        {
            return Result.Failure(
                HallLayoutErrors.SeatNotFound);
        }

        _seats.Remove(layoutSeat);

        return Result.Success();
    }

    internal Result Lock()
    {
        if (IsLocked)
        {
            return Result.Failure(
                HallLayoutErrors.AlreadyLocked);
        }

        IsLocked = true;

        return Result.Success();
    }

    internal void MarkAsNotCurrent()
    {
        IsCurrent = false;
        IsLocked = true;
    }
    private static bool IsValidCoordinate(decimal value)
    => value is >= 0m and <= 1m;

    private static int GetRowNumber(string rowLabel)
    {
        var result = 0;

        foreach (var character in rowLabel.ToUpperInvariant())
        {
            if (character is < 'A' or > 'Z')
                return -1;

            result = (result * 26) + (character - 'A' + 1);
        }

        return result;
    }
}