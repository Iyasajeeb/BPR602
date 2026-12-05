
using Ticketak.Domain.Common.ValueObjects;
using Ticketak.Domain.Payments.Refund;

namespace Ticketak.Domain.Tests.Payments;

public class RefundTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    private static Money Money(decimal amount)
        => MoneyFactory(amount);

    private static Ticketak.Domain.Common.ValueObjects.Money MoneyFactory(
        decimal amount)
        => Ticketak.Domain.Common.ValueObjects.Money.Create(
            amount, "SYP").Value;

    private static Refund CreateRefund(decimal amount = 20000)
    {
        var result = Refund.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Money(amount),
            Money(40000),
            RefundDestination.InAppWallet,
            Guid.NewGuid().ToString(),
            Now);

        Assert.True(result.IsSuccess);

        return result.Value;
    }

    [Fact]
    public void Create_WithValidData_ShouldCreatePendingRefund()
    {
        var refund = CreateRefund();

        Assert.Equal(RefundStatus.Pending, refund.Status);
        Assert.Equal(20000, refund.Amount.Amount);
    }

    [Fact]
    public void Create_ExceedingOriginalAllocation_ShouldFail()
    {
        var result = Refund.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Money(50000),
            Money(40000),
            RefundDestination.InAppWallet,
            "refund-001",
            Now);

        Assert.True(result.IsFailure);
        Assert.Equal(
            RefundErrors.ExceedsAllocation.Code,
            result.Errors.Single().Code);
    }

    [Fact]
    public void Create_WithZeroAmount_ShouldFail()
    {
        var result = Refund.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Money(0),
            Money(40000),
            RefundDestination.InAppWallet,
            "refund-001",
            Now);

        Assert.True(result.IsFailure);
        Assert.Equal(
            RefundErrors.InvalidAmount.Code,
            result.Errors.Single().Code);
    }


    [Fact]
    public void Create_WithDifferentCurrency_ShouldFail()
    {
        var result = Refund.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Ticketak.Domain.Common.ValueObjects.Money.Create(
                20000, "USD").Value,
            Money(40000),
            RefundDestination.InAppWallet,
            "refund-001",
            Now);

        Assert.True(result.IsFailure);
        Assert.Equal(
            RefundErrors.CurrencyMismatch.Code,
            result.Errors.Single().Code);
    }

    [Fact]
    public void StartProcessing_WithWalletDestination_ShouldSucceed()
    {
        var refund = CreateRefund();

        var result = refund.StartProcessing(Now.AddMinutes(1));

        Assert.True(result.IsSuccess);
        Assert.Equal(RefundStatus.Processing, refund.Status);
    }

    [Fact]
    public void StartProcessing_OriginalPaymentWithoutProviderReference_ShouldFail()
    {
        var result = Refund.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Money(20000),
            Money(40000),
            RefundDestination.OriginalPaymentMethod,
            "refund-001",
            Now);

        var refund = result.Value;

        var processingResult = refund.StartProcessing(
            Now.AddMinutes(1));

        Assert.True(processingResult.IsFailure);
        Assert.Equal(RefundStatus.Pending, refund.Status);
    }

    [Fact]
    public void MarkSucceeded_AfterProcessing_ShouldSucceed()
    {
        var refund = CreateRefund();

        refund.StartProcessing(Now.AddMinutes(1));

        var result = refund.MarkSucceeded(Now.AddMinutes(2));

        Assert.True(result.IsSuccess);
        Assert.Equal(RefundStatus.Succeeded, refund.Status);
    }

    [Fact]
    public void MarkFailed_WithoutFailureReason_ShouldFail()
    {
        var refund = CreateRefund();

        refund.StartProcessing(Now.AddMinutes(1));

        var result = refund.MarkFailed(
            " ",
            Now.AddMinutes(2));

        Assert.True(result.IsFailure);
        Assert.Equal(RefundStatus.Processing, refund.Status);
    }

    [Fact]
    public void MarkFailed_WithValidReason_ShouldSucceed()
    {
        var refund = CreateRefund();

        refund.StartProcessing(Now.AddMinutes(1));

        var result = refund.MarkFailed(
            "Provider rejected refund.",
            Now.AddMinutes(2));

        Assert.True(result.IsSuccess);
        Assert.Equal(RefundStatus.Failed, refund.Status);
    }

    [Fact]
    public void MarkSucceeded_BeforeProcessing_ShouldFail()
    {
        var refund = CreateRefund();

        var result = refund.MarkSucceeded(Now.AddMinutes(1));

        Assert.True(result.IsFailure);
        Assert.Equal(RefundStatus.Pending, refund.Status);
    }
}
