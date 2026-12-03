using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.CinemaManagement.Halls.HallLayouts;

public sealed class HallLayoutSeat : Entity
{
    public Guid SeatId { get; private set; }

    public string RowLabel { get; private set; } = null!;

    public int ColumnNumber { get; private set; }

    public decimal PositionX { get; private set; }

    public decimal PositionY { get; private set; }

    private HallLayoutSeat()
    {
        // For EF Core
    }

    internal HallLayoutSeat(
        Guid seatId,
        string rowLabel,
        int columnNumber,
        decimal positionX,
        decimal positionY)
    {
        SeatId = seatId;
        RowLabel = rowLabel;
        ColumnNumber = columnNumber;
        PositionX = positionX;
        PositionY = positionY;
    }
}