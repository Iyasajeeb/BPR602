
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Common.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }

    public string CurrencyCode { get; }

    private Money(decimal amount, string currencyCode)
    {
        Amount = amount;
        CurrencyCode = currencyCode;
    }

    public static Result<Money> Create(
        decimal amount,
        string currencyCode)
    {
        if (string.IsNullOrWhiteSpace(currencyCode))
        {
            return Result<Money>.Failure(
                Error.Validation(
                    "Money.InvalidCurrency",
                    "Currency code is required."));
        }

        currencyCode = currencyCode.Trim();

        if (currencyCode.Length != 3 ||
            !currencyCode.All(char.IsAsciiLetter))
        {
            return Result<Money>.Failure(
                Error.Validation(
                    "Money.InvalidCurrency",
                    "Currency code must contain exactly three letters."));
        }

        currencyCode = currencyCode.ToUpperInvariant();

        return Result<Money>.Success(
            new Money(amount, currencyCode));
    }

    public Result<Money> Add(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (CurrencyCode != other.CurrencyCode)
        {
            return CurrencyMismatch();
        }

        return Result<Money>.Success(
            new Money(
                Amount + other.Amount,
                CurrencyCode));
    }

    public Result<Money> Subtract(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (CurrencyCode != other.CurrencyCode)
        {
            return CurrencyMismatch();
        }

        return Result<Money>.Success(
            new Money(
                Amount - other.Amount,
                CurrencyCode));
    }

    public Result<int> CompareTo(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (CurrencyCode != other.CurrencyCode)
        {
            return Result<int>.Failure(
                Error.Validation(
                    "Money.CurrencyMismatch",
                    "Cannot compare amounts with different currencies."));
        }

        return Result<int>.Success(
            Amount.CompareTo(other.Amount));
    }

    public bool IsPositive => Amount > 0;

    public bool IsNegative => Amount < 0;

    public bool IsZero => Amount == 0;

    private Result<Money> CurrencyMismatch()
    {
        return Result<Money>.Failure(
            Error.Validation(
                "Money.CurrencyMismatch",
                "Cannot perform this operation with different currencies."));
    }
}
