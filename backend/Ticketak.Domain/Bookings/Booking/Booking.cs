
using Ticketak.Domain.Booking.Events;
using Ticketak.Domain.Booking.Tickets;
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Common.ValueObjects;

namespace Ticketak.Domain.Bookings.Booking;

public sealed class Booking : AggregateRoot
{
    private readonly List<Ticket> _tickets = [];

    public Guid UserId { get; private set; }
    public Guid ScreeningId { get; private set; }
    public Guid SeatHoldId { get; private set; }

    public BookingStatus Status { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? ConfirmedAtUtc { get; private set; }
    public DateTimeOffset? CancelledAtUtc { get; private set; }
    public DateTimeOffset? ExpiredAtUtc { get; private set; }

    public BookingCancellationReason? CancellationReason { get; private set; }
    public IReadOnlyCollection<Ticket> Tickets => _tickets.AsReadOnly();

    private Booking()
    {
    }

    private Booking(
        Guid userId,
        Guid screeningId,
        Guid seatHoldId,
        DateTimeOffset createdAtUtc)
    {
        UserId = userId;
        ScreeningId = screeningId;
        SeatHoldId = seatHoldId;

        CreatedAtUtc = createdAtUtc;
        Status = BookingStatus.Pending;
    }

    public static Result<Booking> Create(
        Guid userId,
        Guid screeningId,
        Guid seatHoldId,
        DateTimeOffset? createdAtUtc = null)
    {
        if (userId == Guid.Empty)
            return Result<Booking>.Failure(BookingErrors.UserRequired);

        if (screeningId == Guid.Empty)
            return Result<Booking>.Failure(BookingErrors.ScreeningRequired);

        if (seatHoldId == Guid.Empty)
            return Result<Booking>.Failure(BookingErrors.SeatHoldRequired);

        var timestamp = (createdAtUtc ?? DateTimeOffset.UtcNow)
            .ToUniversalTime();

        if (timestamp == default)
            return Result<Booking>.Failure(BookingErrors.InvalidTimestamp);

        var booking = new Booking(
            userId,
            screeningId,
            seatHoldId,
            timestamp);

        return Result<Booking>.Success(booking);
    }

    public Result Confirm(DateTimeOffset? confirmedAtUtc = null)
    {
        if (Status == BookingStatus.Confirmed)
            return Result.Failure(BookingErrors.AlreadyConfirmed);

        if (Status != BookingStatus.Pending)
            return Result.Failure(BookingErrors.CannotConfirm);

        if (_tickets.Count == 0)
            return Result.Failure(BookingErrors.CannotConfirm);

        if (_tickets.Any(t => t.Status != TicketStatus.Issued))
            return Result.Failure(BookingErrors.CannotConfirm);

        var timestamp = (confirmedAtUtc ?? DateTimeOffset.UtcNow)
            .ToUniversalTime();

        if (_tickets.Any(t => t.IssuedAtUtc > timestamp))
            return Result.Failure(BookingErrors.InvalidTimestamp);

        if (!IsValidTimestamp(timestamp))
            return Result.Failure(BookingErrors.InvalidTimestamp);

        Status = BookingStatus.Confirmed;
        ConfirmedAtUtc = timestamp;

        RaiseDomainEvent(
            new BookingConfirmedEvent(
                Id,
                UserId,
                ScreeningId));

        return Result.Success();
    }

    public Result Cancel(
        BookingCancellationReason reason,
        DateTimeOffset? cancelledAtUtc = null)
    {
        if (Status == BookingStatus.Cancelled)
            return Result.Failure(BookingErrors.AlreadyCancelled);

        if (Status == BookingStatus.Expired)
            return Result.Failure(BookingErrors.AlreadyExpired);

        if (Status is not (BookingStatus.Pending or BookingStatus.Confirmed))
            return Result.Failure(BookingErrors.CannotCancel);

        if (!Enum.IsDefined(reason))
            return Result.Failure(BookingErrors.InvalidCancellationReason);

        var timestamp = (cancelledAtUtc ?? DateTimeOffset.UtcNow)
            .ToUniversalTime();

        if (!IsValidTimestamp(timestamp))
            return Result.Failure(BookingErrors.InvalidTimestamp);

        // A booking cannot be cancelled if any ticket has already been used.
        if (_tickets.Any(t => t.Status == TicketStatus.Used))
            return Result.Failure(BookingErrors.CannotCancel);

        // Validate all tickets before mutating any of them.
        if (_tickets.Any(t =>
                t.Status == TicketStatus.Issued &&
                timestamp < t.IssuedAtUtc))
        {
            return Result.Failure(BookingErrors.InvalidTimestamp);
        }

        foreach (var ticket in _tickets.Where(
                     t => t.Status == TicketStatus.Issued))
        {
            var cancelResult = ticket.Cancel(timestamp);

            if (cancelResult.IsFailure)
                return Result.Failure(cancelResult.Errors);
        }
        Status = BookingStatus.Cancelled;
        CancelledAtUtc = timestamp;
        CancellationReason = reason;

        RaiseDomainEvent(
            new BookingCancelledEvent(
                Id,
                UserId,
                ScreeningId,
                reason));

        return Result.Success();
    }

    public Result Expire(DateTimeOffset? expiredAtUtc = null)
    {
        if (Status == BookingStatus.Expired)
            return Result.Failure(BookingErrors.AlreadyExpired);

        if (Status != BookingStatus.Pending)
            return Result.Failure(BookingErrors.CannotExpire);

        var timestamp = (expiredAtUtc ?? DateTimeOffset.UtcNow)
            .ToUniversalTime();

        if (!IsValidTimestamp(timestamp))
            return Result.Failure(BookingErrors.InvalidTimestamp);

        if (_tickets.Any(t => t.Status == TicketStatus.Used))
        {
            return Result.Failure(
                BookingErrors.CannotExpireWithUsedTickets);
        }

        // All validations happen before changing any ticket.
        foreach (var ticket in _tickets.Where(
                     t => t.Status == TicketStatus.Issued))
        {
            var result = ticket.MarkExpired(timestamp);

            if (result.IsFailure)
                return Result.Failure(result.Errors);
        }

        Status = BookingStatus.Expired;
        ExpiredAtUtc = timestamp;

        RaiseDomainEvent(new BookingExpiredEvent(
        Id,
        UserId,
        ScreeningId));

        return Result.Success();
    }
    public Result<Ticket> IssueTicket(
    Guid seatId,
    Money price,
    string qrTokenHash,
    DateTimeOffset? issuedAtUtc = null)
    {
        if (Status != BookingStatus.Pending)
            return Result<Ticket>.Failure(BookingErrors.CannotConfirm);

        if (seatId == Guid.Empty)
            return Result<Ticket>.Failure(TicketErrors.SeatRequired);

        if (price is null || price.Amount <= 0)
            return Result<Ticket>.Failure(TicketErrors.InvalidPrice);

        if (string.IsNullOrWhiteSpace(qrTokenHash))
            return Result<Ticket>.Failure(TicketErrors.InvalidQrTokenHash);

        var normalizedHash = qrTokenHash.Trim();

        if (_tickets.Any(t =>
                string.Equals(
                    t.QrTokenHash,
                    normalizedHash,
                    StringComparison.Ordinal)))
        {
            return Result<Ticket>.Failure(
                BookingErrors.DuplicateQrTokenHash);
        }

        if (_tickets.Any(t => t.SeatId == seatId))
            return Result<Ticket>.Failure(BookingErrors.SeatAlreadyTicketed);

        var timestamp = (issuedAtUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();

        if (timestamp == default || timestamp < CreatedAtUtc)
            return Result<Ticket>.Failure(TicketErrors.InvalidTimestamp);

        var ticket = new Ticket(
            Id,
            ScreeningId,
            seatId,
            price,
            normalizedHash,
            timestamp);

        _tickets.Add(ticket);

        return Result<Ticket>.Success(ticket);
    }
    public Result MarkTicketUsed(
    Guid ticketId,
    DateTimeOffset? usedAtUtc = null)
    {
        if (ticketId == Guid.Empty)
            return Result.Failure(BookingErrors.TicketIdRequired);

        var ticket = _tickets.FirstOrDefault(x => x.Id == ticketId);

        if (ticket is null)
            return Result.Failure(BookingErrors.TicketNotFound);

        if (Status != BookingStatus.Confirmed)
            return Result.Failure(BookingErrors.CannotUseTicket);

        return ticket.MarkUsed(usedAtUtc);
    }

    public Result MarkTicketRefunded(
        Guid ticketId,
        DateTimeOffset? refundedAtUtc = null)
    {
        if (ticketId == Guid.Empty)
            return Result.Failure(BookingErrors.TicketIdRequired);

        var ticket = _tickets.FirstOrDefault(x => x.Id == ticketId);

        if (ticket is null)
            return Result.Failure(BookingErrors.TicketNotFound);

        return ticket.MarkRefunded(refundedAtUtc);
    }
    private bool IsValidTimestamp(DateTimeOffset timestamp)
    {
        if (timestamp == default || timestamp < CreatedAtUtc)
            return false;

        if (ConfirmedAtUtc.HasValue &&
            timestamp < ConfirmedAtUtc.Value)
            return false;

        return true;
    }
}