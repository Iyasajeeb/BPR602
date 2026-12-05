
using Ticketak.Domain.Common.ValueObjects;
using Ticketak.Domain.Payments.Payment;

namespace Ticketak.Domain.Tests.Payments;

public class PaymentTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    private static Money Money(decimal amount)
        => Ticketak.Domain.Common.ValueObjects.Money.Create(
            amount, "SYP").Value;

    private static Payment CreatePayment(decimal amount)
    {
        var result = Payment.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Money(amount),
            PaymentMethod.ShamCash,
            Guid.NewGuid().ToString(),
            Now);

        Assert.True(result.IsSuccess);

        return result.Value;
    }

    [Fact]
    public void Create_ShouldCreatePendingPayment()
    {
        var payment = CreatePayment(100000);

        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Equal(100000, payment.Amount.Amount);
        Assert.Empty(payment.Allocations);
    }

    [Fact]
    public void AddAllocation_WithValidData_ShouldSucceed()
    {
        var payment = CreatePayment(100000);

        var result = payment.AddAllocation(
            Guid.NewGuid(),
            Money(100000));

        Assert.True(result.IsSuccess);
        Assert.Single(payment.Allocations);
    }

    [Fact]
    public void AddAllocation_WithZeroAmount_ShouldFail()
    {
        var payment = CreatePayment(100000);

        var result = payment.AddAllocation(
            Guid.NewGuid(),
            Money(0));

        Assert.True(result.IsFailure);
        Assert.Empty(payment.Allocations);
    }

    [Fact]
    public void AddAllocation_WithDifferentCurrency_ShouldFail()
    {
        var payment = CreatePayment(100000);

        var result = payment.AddAllocation(
            Guid.NewGuid(),
            Domain.Common.ValueObjects.Money.Create(100000, "USD").Value);

        Assert.True(result.IsFailure);
        Assert.Equal(
            PaymentErrors.CurrencyMismatch.Code,
            result.Errors.Single().Code);
    }

    [Fact]
    public void AddAllocation_ExceedingPaymentAmount_ShouldFail()
    {
        var payment = CreatePayment(100000);

        var result = payment.AddAllocation(
            Guid.NewGuid(),
            Money(120000));

        Assert.True(result.IsFailure);
        Assert.Equal(
            PaymentErrors.AllocationExceedsPayment.Code,
            result.Errors.Single().Code);
    }

    [Fact]
    public void AddAllocation_SameTicketTwiceInOnePayment_ShouldFail()
    {
        var payment = CreatePayment(100000);
        var ticketId = Guid.NewGuid();

        payment.AddAllocation(ticketId, Money(40000));

        var result = payment.AddAllocation(
            ticketId,
            Money(60000));

        Assert.True(result.IsFailure);
        Assert.Equal(1, payment.Allocations.Count);
    }

    [Fact]
    public void DifferentPayments_CanAllocateToSameTicket()
    {
        var ticketId = Guid.NewGuid();

        var firstPayment = CreatePayment(40000);
        var secondPayment = CreatePayment(10000);

        var firstResult = firstPayment.AddAllocation(
            ticketId,
            Money(40000));

        var secondResult = secondPayment.AddAllocation(
            ticketId,
            Money(10000));

        Assert.True(firstResult.IsSuccess);
        Assert.True(secondResult.IsSuccess);

        Assert.Equal(ticketId, firstPayment.Allocations.Single().TicketId);
        Assert.Equal(ticketId, secondPayment.Allocations.Single().TicketId);
    }

    [Fact]
    public void StartProcessing_WithIncompleteAllocations_ShouldFail()
    {
        var payment = CreatePayment(100000);

        payment.AddAllocation(Guid.NewGuid(), Money(60000));

        var result = payment.StartProcessing(
            Now.AddMinutes(1),
            "provider-reference");

        Assert.True(result.IsFailure);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
    }

    [Fact]
    public void StartProcessing_WithCompleteAllocations_ShouldSucceed()
    {
        var payment = CreatePayment(100000);

        payment.AddAllocation(Guid.NewGuid(), Money(40000));
        payment.AddAllocation(Guid.NewGuid(), Money(60000));

        var result = payment.StartProcessing(
            Now.AddMinutes(1),
            "provider-reference");

        Assert.True(result.IsSuccess);
        Assert.Equal(PaymentStatus.Processing, payment.Status);
    }

    [Fact]
    public void StartProcessing_ExternalPaymentWithoutProviderReference_ShouldFail()
    {
        var payment = CreatePayment(100000);

        payment.AddAllocation(Guid.NewGuid(), Money(100000));

        var result = payment.StartProcessing(Now.AddMinutes(1));

        Assert.True(result.IsFailure);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
    }

    [Fact]
    public void MarkSucceeded_WhilePending_ShouldFail()
    {
        var payment = CreatePayment(100000);

        var result = payment.MarkSucceeded(Now.AddMinutes(1));

        Assert.True(result.IsFailure);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
    }

    [Fact]
    public void MarkSucceeded_AfterProcessing_ShouldSucceed()
    {
        var payment = CreatePayment(100000);

        payment.AddAllocation(Guid.NewGuid(), Money(100000));
        payment.StartProcessing(Now.AddMinutes(1), "provider-reference");

        var result = payment.MarkSucceeded(Now.AddMinutes(2));

        Assert.True(result.IsSuccess);
        Assert.Equal(PaymentStatus.Succeeded, payment.Status);
        Assert.NotNull(payment.CompletedAtUtc);
    }

    [Fact]
    public void MarkFailed_ShouldMakePaymentTerminal()
    {
        var payment = CreatePayment(100000);

        payment.AddAllocation(Guid.NewGuid(), Money(100000));
        payment.StartProcessing(Now.AddMinutes(1), "provider-reference");

        var result = payment.MarkFailed(
            "Provider declined payment.",
            Now.AddMinutes(2));

        Assert.True(result.IsSuccess);
        Assert.Equal(PaymentStatus.Failed, payment.Status);

        var retryResult = payment.StartProcessing(
            Now.AddMinutes(3),
            "another-reference");

        Assert.True(retryResult.IsFailure);
        Assert.Equal(PaymentStatus.Failed, payment.Status);
    }

    [Fact]
    public void Retry_ShouldUseNewPaymentAttempt()
    {
        var firstPayment = CreatePayment(100000);
        var secondPayment = CreatePayment(100000);

        Assert.NotEqual(firstPayment.Id, secondPayment.Id);
    }
}
