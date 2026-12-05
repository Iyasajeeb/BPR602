
using Ticketak.Domain.Common.ValueObjects;
using Ticketak.Domain.Payments.Wallet;

namespace Ticketak.Domain.Tests.Payments;

public class WalletTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    private static Money Money(decimal amount)
        => Ticketak.Domain.Common.ValueObjects.Money.Create(
            amount, "SYP").Value;

    private static Wallet CreateWallet()
    {
        var result = Wallet.Create(
            Guid.NewGuid(),
            "SYP",
            Now);

        Assert.True(result.IsSuccess);

        return result.Value;
    }

    [Fact]
    public void Create_ShouldStartWithZeroBalance()
    {
        var wallet = CreateWallet();

        Assert.Equal(WalletStatus.Active, wallet.Status);
        Assert.Equal(0, wallet.Balance.Amount);
        Assert.Equal("SYP", wallet.Balance.CurrencyCode);
    }

    [Fact]
    public void CreditDeposit_ShouldIncreaseBalance()
    {
        var wallet = CreateWallet();

        var result = wallet.CreditDeposit(
            Money(100000),
            Guid.NewGuid(),
            "deposit-001",
            Now.AddMinutes(1));

        Assert.True(result.IsSuccess);
        Assert.Equal(100000, wallet.Balance.Amount);
        Assert.Equal(100000, result.Value.BalanceAfter.Amount);
        Assert.Equal(WalletTransactionType.Deposit, result.Value.Type);
    }

    [Fact]
    public void CreditRefund_ShouldIncreaseBalance()
    {
        var wallet = CreateWallet();

        var result = wallet.CreditRefund(
            Money(50000),
            Guid.NewGuid(),
            "refund-001",
            Now.AddMinutes(1));

        Assert.True(result.IsSuccess);
        Assert.Equal(50000, wallet.Balance.Amount);
        Assert.Equal(WalletTransactionType.Refund, result.Value.Type);
    }

    [Fact]
    public void DebitForBooking_WithSufficientBalance_ShouldSucceed()
    {
        var wallet = CreateWallet();

        wallet.CreditDeposit(
            Money(100000),
            Guid.NewGuid(),
            "deposit-001",
            Now.AddMinutes(1));

        var result = wallet.DebitForBooking(
            Money(40000),
            Guid.NewGuid(),
            "booking-payment-001",
            Now.AddMinutes(2));

        Assert.True(result.IsSuccess);
        Assert.Equal(60000, wallet.Balance.Amount);
        Assert.Equal(60000, result.Value.BalanceAfter.Amount);
    }

    [Fact]
    public void DebitForBooking_WithInsufficientBalance_ShouldFailWithoutMutation()
    {
        var wallet = CreateWallet();

        wallet.CreditDeposit(
            Money(30000),
            Guid.NewGuid(),
            "deposit-001",
            Now.AddMinutes(1));

        var result = wallet.DebitForBooking(
            Money(50000),
            Guid.NewGuid(),
            "booking-payment-001",
            Now.AddMinutes(2));

        Assert.True(result.IsFailure);
        Assert.Equal(
            WalletErrors.InsufficientBalance.Code,
            result.Errors.Single().Code);

        Assert.Equal(30000, wallet.Balance.Amount);
    }

    [Fact]
    public void Credit_WithDifferentCurrency_ShouldFailWithoutMutation()
    {
        var wallet = CreateWallet();

        var result = wallet.CreditDeposit(
            Domain.Common.ValueObjects.Money.Create(100, "USD").Value,
            Guid.NewGuid(),
            "deposit-001",
            Now.AddMinutes(1));

        Assert.True(result.IsFailure);
        Assert.Equal(0, wallet.Balance.Amount);
    }

    [Fact]
    public void Suspend_ShouldPreventTransactions()
    {
        var wallet = CreateWallet();

        wallet.Suspend();

        var result = wallet.CreditDeposit(
            Money(10000),
            Guid.NewGuid(),
            "deposit-001",
            Now.AddMinutes(1));

        Assert.True(result.IsFailure);
        Assert.Equal(WalletStatus.Suspended, wallet.Status);
        Assert.Equal(0, wallet.Balance.Amount);
    }

    [Fact]
    public void Activate_ShouldReactivateSuspendedWallet()
    {
        var wallet = CreateWallet();

        wallet.Suspend();

        var result = wallet.Activate();

        Assert.True(result.IsSuccess);
        Assert.Equal(WalletStatus.Active, wallet.Status);
    }

    [Fact]
    public void Close_WithNonZeroBalance_ShouldFail()
    {
        var wallet = CreateWallet();

        wallet.CreditDeposit(
            Money(10000),
            Guid.NewGuid(),
            "deposit-001",
            Now.AddMinutes(1));

        var result = wallet.Close();

        Assert.True(result.IsFailure);
        Assert.Equal(WalletStatus.Active, wallet.Status);
    }

    [Fact]
    public void Close_WithZeroBalance_ShouldSucceed()
    {
        var wallet = CreateWallet();

        var result = wallet.Close();

        Assert.True(result.IsSuccess);
        Assert.Equal(WalletStatus.Closed, wallet.Status);
    }

    [Fact]
    public void ClosedWallet_ShouldRejectTransactions()
    {
        var wallet = CreateWallet();

        wallet.Close();

        var result = wallet.CreditDeposit(
            Money(10000),
            Guid.NewGuid(),
            "deposit-001",
            Now.AddMinutes(1));

        Assert.True(result.IsFailure);
        Assert.Equal(0, wallet.Balance.Amount);
    }
}
