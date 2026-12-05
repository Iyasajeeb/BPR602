
using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.Booking.SeatHold;

public sealed class SeatHoldItem : Entity
{
    public Guid SeatHoldId { get; private set; }
    public Guid SeatId { get; private set; }

    private SeatHoldItem()
    {
    }

    internal SeatHoldItem(Guid seatHoldId, Guid seatId)
    {
        if (seatHoldId == Guid.Empty)
            throw new ArgumentException(
                "Seat hold ID cannot be empty.",
                nameof(seatHoldId));

        if (seatId == Guid.Empty)
            throw new ArgumentException(
                "Seat ID cannot be empty.",
                nameof(seatId));

        SeatHoldId = seatHoldId;
        SeatId = seatId;
    }
}
