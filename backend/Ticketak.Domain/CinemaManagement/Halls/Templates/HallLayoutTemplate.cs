using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.Halls.Templates;

public sealed class HallLayoutTemplate : AggregateRoot
{
    private readonly List<HallLayoutTemplateSeat> _seats = [];

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public int RowsCount { get; private set; }
    public int ColumnsCount { get; private set; }

    public bool IsActive { get; private set; }

    public IReadOnlyCollection<HallLayoutTemplateSeat> Seats
        => _seats.AsReadOnly();

    private HallLayoutTemplate()
    {
    }

    private HallLayoutTemplate(
        string name,
        string? description,
        int rowsCount,
        int columnsCount)
    {
        Name = name;
        Description = NormalizeDescription(description);
        RowsCount = rowsCount;
        ColumnsCount = columnsCount;
        IsActive = true;
    }

    public static Result<HallLayoutTemplate> Create(
        string name,
        int rowsCount,
        int columnsCount,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<HallLayoutTemplate>.Failure(
                HallLayoutTemplateErrors.NameRequired);
        }

        if (rowsCount <= 0 || columnsCount <= 0)
        {
            return Result<HallLayoutTemplate>.Failure(
                HallLayoutTemplateErrors.InvalidDimensions);
        }

        return Result<HallLayoutTemplate>.Success(
            new HallLayoutTemplate(
                name.Trim(),
                description,
                rowsCount,
                columnsCount));
    }

    public Result UpdateDetails(
        string name,
        string? description)
    {
        if (!IsActive)
        {
            return Result.Failure(
                HallLayoutTemplateErrors.CannotModifyInactive);
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure(
                HallLayoutTemplateErrors.NameRequired);
        }

        Name = name.Trim();
        Description = NormalizeDescription(description);

        return Result.Success();
    }

    public Result UpdateDimensions(
        int rowsCount,
        int columnsCount)
    {
        if (!IsActive)
        {
            return Result.Failure(
                HallLayoutTemplateErrors.CannotModifyInactive);
        }

        if (rowsCount <= 0 || columnsCount <= 0)
        {
            return Result.Failure(
                HallLayoutTemplateErrors.InvalidDimensions);
        }

        var hasOutOfBoundsSeat = _seats.Any(seat =>
            seat.ColumnNumber > columnsCount ||
            GetRowNumber(seat.RowLabel) > rowsCount);

        if (hasOutOfBoundsSeat)
        {
            return Result.Failure(
                HallLayoutTemplateErrors.CannotReduceDimensions);
        }

        RowsCount = rowsCount;
        ColumnsCount = columnsCount;

        return Result.Success();
    }

    public Result AddSeatPosition(
        string rowLabel,
        int columnNumber,
        decimal positionX,
        decimal positionY)
    {
        if (!IsActive)
        {
            return Result.Failure(
                HallLayoutTemplateErrors.CannotModifyInactive);
        }

        if (string.IsNullOrWhiteSpace(rowLabel) ||
            GetRowNumber(rowLabel.Trim()) > RowsCount ||
            columnNumber <= 0 ||
            columnNumber > ColumnsCount ||
            !IsValidCoordinate(positionX) ||
            !IsValidCoordinate(positionY))
        {
            return Result.Failure(
                HallLayoutTemplateErrors.InvalidSeatPosition);
        }

        var normalizedRow = rowLabel.Trim();

        if (_seats.Any(seat =>
                string.Equals(
                    seat.RowLabel,
                    normalizedRow,
                    StringComparison.OrdinalIgnoreCase) &&
                seat.ColumnNumber == columnNumber))
        {
            return Result.Failure(
                HallLayoutTemplateErrors.PositionAlreadyOccupied);
        }

        if (_seats.Any(seat =>
                seat.PositionX == positionX &&
                seat.PositionY == positionY))
        {
            return Result.Failure(
                HallLayoutTemplateErrors.PositionAlreadyOccupied);
        }

        _seats.Add(
            HallLayoutTemplateSeat.Create(
                Id,
                normalizedRow,
                columnNumber,
                positionX,
                positionY));

        return Result.Success();
    }

    public Result RemoveSeatPosition(Guid seatPositionId)
    {
        if (!IsActive)
        {
            return Result.Failure(
                HallLayoutTemplateErrors.CannotModifyInactive);
        }

        var seat = _seats.FirstOrDefault(x => x.Id == seatPositionId);

        if (seat is null)
        {
            return Result.Failure(
                HallLayoutTemplateErrors.SeatPositionNotFound);
        }

        _seats.Remove(seat);

        return Result.Success();
    }

    public Result Activate()
    {
        if (IsActive)
        {
            return Result.Failure(
                HallLayoutTemplateErrors.AlreadyActive);
        }

        IsActive = true;
        return Result.Success();
    }

    public Result Deactivate()
    {
        if (!IsActive)
        {
            return Result.Failure(
                HallLayoutTemplateErrors.AlreadyInactive);
        }

        IsActive = false;
        return Result.Success();
    }

    private static bool IsValidCoordinate(decimal value)
        => value is >= 0m and <= 1m;

    private static int GetRowNumber(string rowLabel)
    {
        // Row labels are expected to be alphabetical:
        // A = 1, B = 2, ..., Z = 26, AA = 27.
        var result = 0;

        foreach (var character in rowLabel.ToUpperInvariant())
        {
            if (character is < 'A' or > 'Z')
            {
                return int.MaxValue;
            }

            result = (result * 26) + (character - 'A' + 1);
        }

        return result;
    }

    private static string? NormalizeDescription(string? description)
        => string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
}