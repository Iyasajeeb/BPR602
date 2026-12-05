
using Ticketak.Domain.Common.ValueObjects;

namespace Ticketak.Domain.Tests.Common.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Create_WithValidCurrency_ShouldSucceed()
    {
        // Act
        var result = Money.Create(100, "SYP");

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(100, result.Value.Amount);
        Assert.Equal("SYP", result.Value.CurrencyCode);
    }

    [Fact]
    public void Create_ShouldNormalizeCurrencyCode()
    {
        // Act
        var result = Money.Create(100, " syp ");

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("SYP", result.Value.CurrencyCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("US")]
    [InlineData("USDD")]
    [InlineData("S1P")]
    [InlineData("S@P")]
    public void Create_WithInvalidCurrency_ShouldFail(string? currency)
    {
        // Act
        var result = Money.Create(100, currency!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(
            "Money.InvalidCurrency",
            result.Errors.Single().Code);
    }

    [Fact]
    public void Create_WithNegativeAmount_ShouldSucceed()
    {
        // Money itself does not enforce positivity.
        // Aggregates enforce positivity when required.

        var result = Money.Create(-50, "SYP");

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.IsNegative);
    }

    [Fact]
    public void Add_WithSameCurrency_ShouldReturnCorrectAmount()
    {
        var first = Money.Create(100, "SYP").Value;
        var second = Money.Create(50, "SYP").Value;

        var result = first.Add(second);

        Assert.True(result.IsSuccess);
        Assert.Equal(150, result.Value.Amount);
        Assert.Equal("SYP", result.Value.CurrencyCode);
    }

    [Fact]
    public void Add_WithDifferentCurrencies_ShouldFail()
    {
        var first = Money.Create(100, "SYP").Value;
        var second = Money.Create(50, "USD").Value;

        var result = first.Add(second);

        Assert.True(result.IsFailure);
        Assert.Equal(
            "Money.CurrencyMismatch",
            result.Errors.Single().Code);
    }

    [Fact]
    public void Subtract_WithSameCurrency_ShouldReturnCorrectAmount()
    {
        var first = Money.Create(100, "SYP").Value;
        var second = Money.Create(30, "SYP").Value;

        var result = first.Subtract(second);

        Assert.True(result.IsSuccess);
        Assert.Equal(70, result.Value.Amount);
    }

    [Fact]
    public void Subtract_CanProduceNegativeAmount()
    {
        var first = Money.Create(20, "SYP").Value;
        var second = Money.Create(50, "SYP").Value;

        var result = first.Subtract(second);

        Assert.True(result.IsSuccess);
        Assert.Equal(-30, result.Value.Amount);
    }

    [Fact]
    public void CompareTo_WithSameCurrency_ShouldCompareAmounts()
    {
        var first = Money.Create(100, "SYP").Value;
        var second = Money.Create(150, "SYP").Value;

        var result = first.CompareTo(second);

        Assert.True(result.IsSuccess);
        Assert.Equal(-1, result.Value);
    }

    [Fact]
    public void CompareTo_WithDifferentCurrencies_ShouldFail()
    {
        var first = Money.Create(100, "SYP").Value;
        var second = Money.Create(100, "USD").Value;

        var result = first.CompareTo(second);

        Assert.True(result.IsFailure);
        Assert.Equal(
            "Money.CurrencyMismatch",
            result.Errors.Single().Code);
    }

    [Theory]
    [InlineData(100, true, false, false)]
    [InlineData(-100, false, true, false)]
    [InlineData(0, false, false, true)]
    public void AmountProperties_ShouldReflectAmount(
        decimal amount,
        bool isPositive,
        bool isNegative,
        bool isZero)
    {
        var money = Money.Create(amount, "SYP").Value;

        Assert.Equal(isPositive, money.IsPositive);
        Assert.Equal(isNegative, money.IsNegative);
        Assert.Equal(isZero, money.IsZero);
    }
}
