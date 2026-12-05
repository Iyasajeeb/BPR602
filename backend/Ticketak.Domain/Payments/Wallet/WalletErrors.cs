using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Payments.Wallet;

public static class WalletErrors
{
    public static readonly Error UserRequired =
        Error.Validation("Wallet.UserRequired", "User ID is required.");

    public static readonly Error InvalidCurrency =
        Error.Validation("Wallet.InvalidCurrency", "Wallet currency is invalid.");

    public static readonly Error InvalidAmount =
        Error.Validation("Wallet.InvalidAmount", "Transaction amount must be greater than zero.");

    public static readonly Error InvalidReference =
        Error.Validation("Wallet.InvalidReference", "Transaction reference is required.");

    public static readonly Error IdempotencyKeyRequired =
        Error.Validation("Wallet.IdempotencyKeyRequired", "Idempotency key is required.");

    public static readonly Error InvalidTimestamp =
        Error.Validation("Wallet.InvalidTimestamp", "The supplied timestamp is invalid.");

    public static readonly Error CurrencyMismatch =
        Error.Validation("Wallet.CurrencyMismatch", "Transaction currency must match wallet currency.");

    public static readonly Error InsufficientBalance =
        Error.Conflict("Wallet.InsufficientBalance", "Wallet balance is insufficient.");

    public static readonly Error DuplicateTransaction =
        Error.Conflict("Wallet.DuplicateTransaction", "This transaction has already been recorded.");

    public static readonly Error WalletNotActive =
        Error.Conflict("Wallet.WalletNotActive", "Wallet is not active.");

    public static readonly Error CannotSuspend =
        Error.Conflict("Wallet.CannotSuspend", "Wallet cannot be suspended in its current state.");

    public static readonly Error CannotActivate =
        Error.Conflict("Wallet.CannotActivate", "Wallet cannot be activated in its current state.");

    public static readonly Error CannotClose =
        Error.Conflict("Wallet.CannotClose", "Wallet cannot be closed in its current state.");

    public static readonly Error BalanceMustBeZero =
        Error.Conflict("Wallet.BalanceMustBeZero", "Wallet balance must be zero before closing.");

    public static readonly Error InvalidTransactionType =
        Error.Validation(
            "Wallet.InvalidTransactionType",
            "A valid wallet transaction type is required.");

}