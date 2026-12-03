using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Common.ValueObjects;

namespace Ticketak.Domain.Booking.Tickets;

public sealed class Ticket : Entity
{
    public Guid BookingId { get; private set; }
    public Guid ScreeningId { get; private set; }
    public Guid SeatId { get; private set; }

    public Money Price { get; private set; } = null!;

    // Store the hash only. Never store the original QR token.
    public string QrTokenHash { get; private set; } = string.Empty;
    public DateTimeOffset? ExpiredAtUtc { get; private set; }
    public TicketStatus Status { get; private set; }

    public DateTimeOffset IssuedAtUtc { get; private set; }
    public DateTimeOffset? UsedAtUtc { get; private set; }
    public DateTimeOffset? CancelledAtUtc { get; private set; }
    public DateTimeOffset? RefundedAtUtc { get; private set; }

    private Ticket()
    {
    }

    // Only the Booking aggregate should create tickets.
    internal Ticket(
        Guid bookingId,
        Guid screeningId,
        Guid seatId,
        Money price,
        string qrTokenHash,
        DateTimeOffset issuedAtUtc)
    {
        BookingId = bookingId;
        ScreeningId = screeningId;
        SeatId = seatId;
        Price = price;
        QrTokenHash = qrTokenHash;
        IssuedAtUtc = issuedAtUtc;
        Status = TicketStatus.Issued;
    }

    internal Result MarkUsed(DateTimeOffset? usedAtUtc = null)
    {
        if (Status == TicketStatus.Used)
            return Result.Failure(TicketErrors.AlreadyUsed);

        if (Status != TicketStatus.Issued)
            return Result.Failure(TicketErrors.CannotUse);

        var timestamp = (usedAtUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();

        if (timestamp == default || timestamp < IssuedAtUtc)
            return Result.Failure(TicketErrors.InvalidTimestamp);

        Status = TicketStatus.Used;
        UsedAtUtc = timestamp;

        return Result.Success();
    }

    internal Result Cancel(DateTimeOffset? cancelledAtUtc = null)
    {
        if (Status == TicketStatus.Cancelled)
            return Result.Failure(TicketErrors.AlreadyCancelled);

        if (Status != TicketStatus.Issued)
            return Result.Failure(TicketErrors.CannotCancel);

        var timestamp = (cancelledAtUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();

        if (timestamp == default || timestamp < IssuedAtUtc)
            return Result.Failure(TicketErrors.InvalidTimestamp);

        Status = TicketStatus.Cancelled;
        CancelledAtUtc = timestamp;

        return Result.Success();
    }

    internal Result MarkRefunded(DateTimeOffset? refundedAtUtc = null)
    {
        if (Status == TicketStatus.Refunded)
            return Result.Failure(TicketErrors.AlreadyRefunded);

        if (Status != TicketStatus.Cancelled)
            return Result.Failure(TicketErrors.CannotRefund);

        var timestamp = (refundedAtUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();

        if (timestamp == default ||
            CancelledAtUtc is null ||
            timestamp < CancelledAtUtc.Value ||
            timestamp < IssuedAtUtc)
        {
            return Result.Failure(TicketErrors.InvalidTimestamp);
        }

        Status = TicketStatus.Refunded;
        RefundedAtUtc = timestamp;

        return Result.Success();
    }
    internal Result MarkExpired(DateTimeOffset expiredAtUtc)
    {
        if (Status == TicketStatus.Expired)
            return Result.Failure(TicketErrors.AlreadyExpired);

        if (Status != TicketStatus.Issued)
            return Result.Failure(TicketErrors.CannotExpire);

        var timestamp = expiredAtUtc.ToUniversalTime();

        if (timestamp == default || timestamp < IssuedAtUtc)
            return Result.Failure(TicketErrors.InvalidTimestamp);

        Status = TicketStatus.Expired;
        ExpiredAtUtc = timestamp;

        return Result.Success();
    }
}