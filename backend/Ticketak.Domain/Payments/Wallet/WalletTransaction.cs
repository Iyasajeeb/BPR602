
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.ValueObjects;

namespace Ticketak.Domain.Payments.Wallet;

public sealed class WalletTransaction : Entity
{
    public Guid WalletId { get; private set; }

    public WalletTransactionType Type { get; private set; }

    public Money Amount { get; private set; } = null!;

    public Money BalanceAfter { get; private set; } = null!;

    public Guid ReferenceId { get; private set; }

    public string IdempotencyKey { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAtUtc { get; private set; }

    private WalletTransaction()
    {
    }

    internal WalletTransaction(
        Guid walletId,
        WalletTransactionType type,
        Money amount,
        Money balanceAfter,
        Guid referenceId,
        string idempotencyKey,
        DateTimeOffset createdAtUtc)
    {
        WalletId = walletId;
        Type = type;
        Amount = amount;
        BalanceAfter = balanceAfter;
        ReferenceId = referenceId;
        IdempotencyKey = idempotencyKey;
        CreatedAtUtc = createdAtUtc;
    }
}
