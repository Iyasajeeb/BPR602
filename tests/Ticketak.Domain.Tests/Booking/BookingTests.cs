
using Ticketak.Domain.Booking.Tickets;
using Ticketak.Domain.Bookings.Booking;
using Ticketak.Domain.Common.ValueObjects;
namespace Ticketak.Domain.Tests.Booking;

public class BookingTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    private static Bookings.Booking.Booking CreateBooking()
    {
        var result = Bookings.Booking.Booking.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Now);

        Assert.True(result.IsSuccess);

        return result.Value;
    }

    private static Money Price(decimal amount = 50000)
        => Money.Create(amount, "SYP").Value;

    [Fact]
    public void Create_WithValidData_ShouldCreatePendingBooking()
    {
        var booking = CreateBooking();

        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.Empty(booking.Tickets);
    }

    [Fact]
    public void Create_WithEmptyUserId_ShouldFail()
    {
        var result = Bookings.Booking.Booking.Create(
            Guid.Empty,
            Guid.NewGuid(),
            Guid.NewGuid(),
            Now);

        Assert.True(result.IsFailure);
        Assert.Equal(
            BookingErrors.UserRequired.Code,
            result.Errors.Single().Code);
    }

    [Fact]
    public void Confirm_WithoutTickets_ShouldFail()
    {
        var booking = CreateBooking();

        var result = booking.Confirm(Now.AddMinutes(1));

        Assert.True(result.IsFailure);
        Assert.Equal(BookingStatus.Pending, booking.Status);
    }

    [Fact]
    public void IssueTicket_WithValidData_ShouldSucceed()
    {
        var booking = CreateBooking();

        var result = booking.IssueTicket(
            Guid.NewGuid(),
            Price(),
            "qr-hash-001",
            Now.AddMinutes(1));

        Assert.True(result.IsSuccess);
        Assert.Single(booking.Tickets);
        Assert.Equal(TicketStatus.Issued, result.Value.Status);
    }

    [Fact]
    public void IssueTicket_WithDuplicateSeat_ShouldFail()
    {
        var booking = CreateBooking();
        var seatId = Guid.NewGuid();

        booking.IssueTicket(
            seatId,
            Price(),
            "hash-001",
            Now.AddMinutes(1));

        var result = booking.IssueTicket(
            seatId,
            Price(),
            "hash-002",
            Now.AddMinutes(2));

        Assert.True(result.IsFailure);
        Assert.Equal(
            BookingErrors.SeatAlreadyTicketed.Code,
            result.Errors.Single().Code);

        Assert.Single(booking.Tickets);
    }

    [Fact]
    public void IssueTicket_WithDuplicateQrHash_ShouldFail()
    {
        var booking = CreateBooking();

        booking.IssueTicket(
            Guid.NewGuid(),
            Price(),
            "same-hash",
            Now.AddMinutes(1));

        var result = booking.IssueTicket(
            Guid.NewGuid(),
            Price(),
            "same-hash",
            Now.AddMinutes(2));

        Assert.True(result.IsFailure);
        Assert.Equal(
            BookingErrors.DuplicateQrTokenHash.Code,
            result.Errors.Single().Code);
    }

    [Fact]
    public void Confirm_WithIssuedTickets_ShouldSucceed()
    {
        var booking = CreateBooking();

        booking.IssueTicket(
            Guid.NewGuid(),
            Price(),
            "hash-001",
            Now.AddMinutes(1));

        var result = booking.Confirm(Now.AddMinutes(2));

        Assert.True(result.IsSuccess);
        Assert.Equal(BookingStatus.Confirmed, booking.Status);
        Assert.NotNull(booking.ConfirmedAtUtc);
    }

    [Fact]
    public void Confirm_Twice_ShouldFail()
    {
        var booking = CreateBooking();

        booking.IssueTicket(
            Guid.NewGuid(),
            Price(),
            "hash-001",
            Now.AddMinutes(1));

        booking.Confirm(Now.AddMinutes(2));

        var result = booking.Confirm(Now.AddMinutes(3));

        Assert.True(result.IsFailure);
        Assert.Equal(
            BookingErrors.AlreadyConfirmed.Code,
            result.Errors.Single().Code);
    }

    [Fact]
    public void MarkTicketUsed_BeforeConfirmation_ShouldFail()
    {
        var booking = CreateBooking();

        var ticket = booking.IssueTicket(
            Guid.NewGuid(),
            Price(),
            "hash-001",
            Now.AddMinutes(1)).Value;

        var result = booking.MarkTicketUsed(
            ticket.Id,
            Now.AddMinutes(2));

        Assert.True(result.IsFailure);
        Assert.Equal(TicketStatus.Issued, ticket.Status);
    }

    [Fact]
    public void MarkTicketUsed_AfterConfirmation_ShouldSucceed()
    {
        var booking = CreateBooking();

        var ticket = booking.IssueTicket(
            Guid.NewGuid(),
            Price(),
            "hash-001",
            Now.AddMinutes(1)).Value;

        booking.Confirm(Now.AddMinutes(2));

        var result = booking.MarkTicketUsed(
            ticket.Id,
            Now.AddMinutes(3));

        Assert.True(result.IsSuccess);
        Assert.Equal(TicketStatus.Used, ticket.Status);
    }

    [Fact]
    public void Cancel_WithUsedTicket_ShouldFailWithoutChangingBooking()
    {
        var booking = CreateBooking();

        var ticket = booking.IssueTicket(
            Guid.NewGuid(),
            Price(),
            "hash-001",
            Now.AddMinutes(1)).Value;

        booking.Confirm(Now.AddMinutes(2));
        booking.MarkTicketUsed(ticket.Id, Now.AddMinutes(3));

        var result = booking.Cancel(
            BookingCancellationReason.CustomerRequest,
            Now.AddMinutes(4));

        Assert.True(result.IsFailure);
        Assert.Equal(BookingStatus.Confirmed, booking.Status);
        Assert.Equal(TicketStatus.Used, ticket.Status);
    }

    [Fact]
    public void Cancel_WithIssuedTickets_ShouldCancelBookingAndTickets()
    {
        var booking = CreateBooking();

        var ticket = booking.IssueTicket(
            Guid.NewGuid(),
            Price(),
            "hash-001",
            Now.AddMinutes(1)).Value;

        var result = booking.Cancel(
            BookingCancellationReason.CustomerRequest,
            Now.AddMinutes(2));

        Assert.True(result.IsSuccess);
        Assert.Equal(BookingStatus.Cancelled, booking.Status);
        Assert.Equal(TicketStatus.Cancelled, ticket.Status);
    }

    [Fact]
    public void Expire_PendingBooking_ShouldExpireIssuedTickets()
    {
        var booking = CreateBooking();

        var ticket = booking.IssueTicket(
            Guid.NewGuid(),
            Price(),
            "hash-001",
            Now.AddMinutes(1)).Value;

        var result = booking.Expire(Now.AddMinutes(2));

        Assert.True(result.IsSuccess);
        Assert.Equal(BookingStatus.Expired, booking.Status);
        Assert.Equal(TicketStatus.Expired, ticket.Status);
    }
}
