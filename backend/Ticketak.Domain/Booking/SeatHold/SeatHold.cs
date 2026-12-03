
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Booking.Events;

namespace Ticketak.Domain.Booking.SeatHold;

public sealed class SeatHold : AggregateRoot
{
    private readonly List<SeatHoldItem> _items = [];

    public Guid UserId { get; private set; }
    public Guid ScreeningId { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset ExpiresAtUtc { get; private set; }
    public DateTimeOffset? ConfirmedAtUtc { get; private set; }
    public DateTimeOffset? ReleasedAtUtc { get; private set; }
    public SeatHoldStatus Status { get; private set; }

    public IReadOnlyCollection<SeatHoldItem> Items =>
        _items.AsReadOnly();

    private SeatHold()
    {
    }

    private SeatHold(
        Guid userId,
        Guid screeningId,
        DateTimeOffset createdAtUtc,
        DateTimeOffset expiresAtUtc)
    {
        UserId = userId;
        ScreeningId = screeningId;
        CreatedAtUtc = createdAtUtc;
        ExpiresAtUtc = expiresAtUtc;
        Status = SeatHoldStatus.Active;
    }

    public static Result<SeatHold> Create(
        Guid userId,
        Guid screeningId,
        IEnumerable<Guid> seatIds,
        DateTimeOffset expiresAtUtc,
        DateTimeOffset? createdAtUtc = null)
    {
        if (userId == Guid.Empty)
            return Result<SeatHold>.Failure(SeatHoldErrors.UserRequired);

        if (screeningId == Guid.Empty)
            return Result<SeatHold>.Failure(SeatHoldErrors.ScreeningRequired);

        ArgumentNullException.ThrowIfNull(seatIds);

        var seats = seatIds.ToArray();

        if (seats.Length == 0)
            return Result<SeatHold>.Failure(SeatHoldErrors.NoSeatsProvided);

        if (seats.Any(id => id == Guid.Empty))
            return Result<SeatHold>.Failure(SeatHoldErrors.SeatRequired);

        if (seats.Distinct().Count() != seats.Length)
            return Result<SeatHold>.Failure(SeatHoldErrors.DuplicateSeat);

        var createdAt = (createdAtUtc ?? DateTimeOffset.UtcNow)
            .ToUniversalTime();

        var expiresAt = expiresAtUtc.ToUniversalTime();

        if (createdAt == default || expiresAt == default)
            return Result<SeatHold>.Failure(SeatHoldErrors.InvalidTimestamp);

        if (expiresAt <= createdAt)
            return Result<SeatHold>.Failure(SeatHoldErrors.InvalidExpiration);

        var seatHold = new SeatHold(
            userId,
            screeningId,
            createdAt,
            expiresAt);

        foreach (var seatId in seats)
        {
            seatHold._items.Add(
                new SeatHoldItem(seatHold.Id, seatId));
        }

        seatHold.RaiseDomainEvent(
            new SeatHoldCreatedEvent(
                seatHold.Id,
                userId,
                screeningId,
                expiresAt));

        return Result<SeatHold>.Success(seatHold);
    }

    public Result AddSeat(
        Guid seatId,
        DateTimeOffset? nowUtc = null)
    {
        if (seatId == Guid.Empty)
            return Result.Failure(SeatHoldErrors.SeatRequired);

        var timestamp = (nowUtc ?? DateTimeOffset.UtcNow)
            .ToUniversalTime();

        var availabilityResult = EnsureModifiableAt(timestamp);

        if (availabilityResult.IsFailure)
            return availabilityResult;

        if (_items.Any(item => item.SeatId == seatId))
            return Result.Failure(SeatHoldErrors.DuplicateSeat);

        _items.Add(new SeatHoldItem(Id, seatId));

        return Result.Success();
    }

    public Result RemoveSeat(
        Guid seatId,
        DateTimeOffset? nowUtc = null)
    {
        if (seatId == Guid.Empty)
            return Result.Failure(SeatHoldErrors.SeatRequired);

        var timestamp = (nowUtc ?? DateTimeOffset.UtcNow)
            .ToUniversalTime();

        var availabilityResult = EnsureModifiableAt(timestamp);

        if (availabilityResult.IsFailure)
            return availabilityResult;

        var item = _items.FirstOrDefault(x => x.SeatId == seatId);

        if (item is null)
            return Result.Failure(SeatHoldErrors.SeatNotFound);

        if (_items.Count == 1)
            return Result.Failure(SeatHoldErrors.CannotRemoveLastSeat);

        _items.Remove(item);

        return Result.Success();
    }

    public Result Confirm(DateTimeOffset? confirmedAtUtc = null)
    {
        if (Status == SeatHoldStatus.Confirmed)
            return Result.Failure(SeatHoldErrors.AlreadyConfirmed);

        if (Status == SeatHoldStatus.Released)
            return Result.Failure(SeatHoldErrors.AlreadyReleased);

        if (Status == SeatHoldStatus.Expired)
            return Result.Failure(SeatHoldErrors.AlreadyExpired);

        var timestamp = (confirmedAtUtc ?? DateTimeOffset.UtcNow)
            .ToUniversalTime();

        if (!IsValidTimestamp(timestamp))
            return Result.Failure(SeatHoldErrors.InvalidTimestamp);

        if (timestamp >= ExpiresAtUtc)
            return Result.Failure(SeatHoldErrors.HoldExpired);

        Status = SeatHoldStatus.Confirmed;
        ConfirmedAtUtc = timestamp;

        return Result.Success();
    }

    public Result Release(DateTimeOffset? releasedAtUtc = null)
    {
        if (Status == SeatHoldStatus.Released)
            return Result.Failure(SeatHoldErrors.AlreadyReleased);

        if (Status == SeatHoldStatus.Confirmed ||
            Status == SeatHoldStatus.Expired)
            return Result.Failure(SeatHoldErrors.CannotRelease);

        var timestamp = (releasedAtUtc ?? DateTimeOffset.UtcNow)
            .ToUniversalTime();

        if (!IsValidTimestamp(timestamp))
            return Result.Failure(SeatHoldErrors.InvalidTimestamp);

        if (timestamp >= ExpiresAtUtc)
            return Result.Failure(SeatHoldErrors.HoldExpired);

        Status = SeatHoldStatus.Released;
        ReleasedAtUtc = timestamp;

        RaiseDomainEvent(
        new SeatHoldReleasedEvent(
        Id,
        UserId,
        ScreeningId));

        return Result.Success();
    }

    public Result Expire(DateTimeOffset? expiredAtUtc = null)
    {
        if (Status == SeatHoldStatus.Expired)
            return Result.Failure(SeatHoldErrors.AlreadyExpired);

        if (Status != SeatHoldStatus.Active)
            return Result.Failure(SeatHoldErrors.CannotModify);

        var timestamp = (expiredAtUtc ?? DateTimeOffset.UtcNow)
            .ToUniversalTime();

        if (!IsValidTimestamp(timestamp))
            return Result.Failure(SeatHoldErrors.InvalidTimestamp);

        if (timestamp < ExpiresAtUtc)
            return Result.Failure(SeatHoldErrors.HoldNotExpired);

        Status = SeatHoldStatus.Expired;

        RaiseDomainEvent(
            new SeatHoldExpiredEvent(
                Id,
                UserId,
                ScreeningId));

        return Result.Success();
    }
    public bool IsActiveAt(DateTimeOffset nowUtc)
    {
        return nowUtc != default &&
               Status == SeatHoldStatus.Active &&
               nowUtc.ToUniversalTime() < ExpiresAtUtc;
    }
    public Result ReleaseAfterBookingCancellation(
    DateTimeOffset? releasedAtUtc = null)
    {
        if (Status == SeatHoldStatus.Released)
            return Result.Failure(SeatHoldErrors.AlreadyReleased);

        if (Status != SeatHoldStatus.Confirmed)
            return Result.Failure(SeatHoldErrors.CannotRelease);

        var timestamp = (releasedAtUtc ?? DateTimeOffset.UtcNow)
            .ToUniversalTime();

        if (!IsValidTimestamp(timestamp))
            return Result.Failure(SeatHoldErrors.InvalidTimestamp);

        if (ConfirmedAtUtc.HasValue &&
            timestamp < ConfirmedAtUtc.Value)
        {
            return Result.Failure(SeatHoldErrors.InvalidTimestamp);
        }

        Status = SeatHoldStatus.Released;
        ReleasedAtUtc = timestamp;

        RaiseDomainEvent(
        new SeatHoldReleasedEvent(  
        Id,
        UserId,
        ScreeningId));

        return Result.Success();
    }
    private Result EnsureModifiableAt(DateTimeOffset timestamp)
    {
        if (Status != SeatHoldStatus.Active)
            return Result.Failure(SeatHoldErrors.CannotModify);

        if (!IsValidTimestamp(timestamp))
            return Result.Failure(SeatHoldErrors.InvalidTimestamp);

        if (timestamp >= ExpiresAtUtc)
            return Result.Failure(SeatHoldErrors.HoldExpired);

        return Result.Success();
    }

    private bool IsValidTimestamp(DateTimeOffset timestamp)
    {
        return timestamp != default &&
               timestamp >= CreatedAtUtc;
    }
}
