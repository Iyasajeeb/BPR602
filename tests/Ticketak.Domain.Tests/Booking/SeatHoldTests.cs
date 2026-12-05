
using Ticketak.Domain.Booking.Events;
using Ticketak.Domain.Booking.SeatHold;

namespace Ticketak.Domain.Tests.Booking;

public class SeatHoldTests
{
    private static readonly DateTimeOffset Now =
    new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    private static SeatHold CreateHold()
    {
        var result = SeatHold.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new[] { Guid.NewGuid(), Guid.NewGuid() },
            Now.AddMinutes(10),
            Now);

        Assert.True(result.IsSuccess);

        return result.Value;
    }

    [Fact]
    public void Create_WithValidSeats_ShouldCreateActiveHold()
    {
        var hold = CreateHold();

        Assert.Equal(SeatHoldStatus.Active, hold.Status);
        Assert.Equal(2, hold.Items.Count);
        Assert.True(hold.IsActiveAt(Now.AddMinutes(1)));
    }

    [Fact]
    public void Create_WithDuplicateSeats_ShouldFail()
    {
        var seatId = Guid.NewGuid();

        var result = SeatHold.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new[] { seatId, seatId },
            Now.AddMinutes(10),
            Now);

        Assert.True(result.IsFailure);
        Assert.Equal(
            SeatHoldErrors.DuplicateSeat.Code,
            result.Errors.Single().Code);
    }

    [Fact]
    public void Create_WithEmptySeats_ShouldFail()
    {
        var result = SeatHold.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Array.Empty<Guid>(),
            Now.AddMinutes(10),
            Now);

        Assert.True(result.IsFailure);
        Assert.Equal(
            SeatHoldErrors.NoSeatsProvided.Code,
            result.Errors.Single().Code);
    }

    [Fact]
    public void AddSeat_WithDuplicateSeat_ShouldFail()
    {
        var hold = CreateHold();
        var existingSeat = hold.Items.First().SeatId;

        var result = hold.AddSeat(
            existingSeat,
            Now.AddMinutes(1));

        Assert.True(result.IsFailure);
        Assert.Equal(2, hold.Items.Count);
    }

    [Fact]
    public void RemoveLastSeat_ShouldFail()
    {
        var seatId = Guid.NewGuid();

        var result = SeatHold.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new[] { seatId },
            Now.AddMinutes(10),
            Now);

        var hold = result.Value;

        var removeResult = hold.RemoveSeat(
            seatId,
            Now.AddMinutes(1));

        Assert.True(removeResult.IsFailure);
        Assert.Single(hold.Items);
    }

    [Fact]
    public void Confirm_BeforeExpiration_ShouldSucceed()
    {
        var hold = CreateHold();

        var result = hold.Confirm(Now.AddMinutes(5));

        Assert.True(result.IsSuccess);
        Assert.Equal(SeatHoldStatus.Confirmed, hold.Status);
    }

    [Fact]
    public void Confirm_AtExpirationTime_ShouldFail()
    {
        var hold = CreateHold();

        var result = hold.Confirm(Now.AddMinutes(10));

        Assert.True(result.IsFailure);
        Assert.Equal(SeatHoldStatus.Active, hold.Status);
    }

    [Fact]
    public void Expire_BeforeExpirationTime_ShouldFail()
    {
        var hold = CreateHold();

        var result = hold.Expire(Now.AddMinutes(5));

        Assert.True(result.IsFailure);
        Assert.Equal(SeatHoldStatus.Active, hold.Status);
    }

    [Fact]
    public void Expire_AtExpirationTime_ShouldSucceed()
    {
        var hold = CreateHold();

        var result = hold.Expire(Now.AddMinutes(10));

        Assert.True(result.IsSuccess);
        Assert.Equal(SeatHoldStatus.Expired, hold.Status);
        Assert.False(hold.IsActiveAt(Now.AddMinutes(10)));
    }

    [Fact]
    public void Release_ActiveHold_ShouldSucceed()
    {
        // Arrange
        var seatHold = CreateHold();

        // Act
        var result = seatHold.Release(Now.AddMinutes(1));

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(SeatHoldStatus.Released, seatHold.Status);

        Assert.Equal(2, seatHold.DomainEvents.Count);

        Assert.Contains(
            seatHold.DomainEvents,
            domainEvent => domainEvent is SeatHoldCreatedEvent);

        Assert.Contains(
            seatHold.DomainEvents,
            domainEvent => domainEvent is SeatHoldReleasedEvent);
    }

    [Fact]
    public void Release_ConfirmedHold_ShouldFail()
    {
        var hold = CreateHold();

        hold.Confirm(Now.AddMinutes(2));

        var result = hold.Release(Now.AddMinutes(3));

        Assert.True(result.IsFailure);
        Assert.Equal(SeatHoldStatus.Confirmed, hold.Status);
    }

    [Fact]
    public void ReleaseAfterBookingCancellation_ShouldReleaseConfirmedHold()
    {
        var hold = CreateHold();

        hold.Confirm(Now.AddMinutes(2));

        var result = hold.ReleaseAfterBookingCancellation(
            Now.AddMinutes(3));

        Assert.True(result.IsSuccess);
        Assert.Equal(SeatHoldStatus.Released, hold.Status);
    }
}
