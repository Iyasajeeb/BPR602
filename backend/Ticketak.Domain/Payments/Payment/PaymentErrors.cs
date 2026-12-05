
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Payments.Payment;

public static class PaymentErrors
{
    public static readonly Error UserRequired =
        Error.Validation("Payment.UserRequired", "User ID is required.");

    public static readonly Error BookingRequired =
        Error.Validation("Payment.BookingRequired", "Booking ID is required.");

    public static readonly Error InvalidAmount =
        Error.Validation("Payment.InvalidAmount", "Payment amount must be greater than zero.");

    public static readonly Error InvalidPaymentMethod =
        Error.Validation("Payment.InvalidPaymentMethod", "A valid payment method is required.");

    public static readonly Error InvalidTimestamp =
        Error.Validation("Payment.InvalidTimestamp", "The supplied timestamp is invalid.");

    public static readonly Error IdempotencyKeyRequired =
        Error.Validation("Payment.IdempotencyKeyRequired", "An idempotency key is required.");

    public static readonly Error CannotStartProcessing =
        Error.Conflict("Payment.CannotStartProcessing", "The payment cannot enter processing in its current state.");

    public static readonly Error CannotComplete =
        Error.Conflict("Payment.CannotComplete", "The payment cannot be completed in its current state.");

    public static readonly Error CannotFail =
        Error.Conflict("Payment.CannotFail", "The payment cannot fail in its current state.");

    public static readonly Error CannotCancel =
        Error.Conflict("Payment.CannotCancel", "The payment cannot be cancelled in its current state.");

    public static readonly Error CannotExpire =
        Error.Conflict("Payment.CannotExpire", "The payment cannot expire in its current state.");

    public static readonly Error ProviderReferenceRequired =
        Error.Validation("Payment.ProviderReferenceRequired", "Provider reference is required.");

    public static readonly Error FailureReasonRequired =
        Error.Validation("Payment.FailureReasonRequired", "A failure reason is required.");

    public static readonly Error InvalidAllocation =
        Error.Validation("Payment.InvalidAllocation", "The provided allocation is invalid.");

    public static readonly Error CurrencyMismatch =
        Error.Validation("Payment.CurrencyMismatch", "The allocation currency does not match the payment currency.");

    public static readonly Error AllocationRequired =
        Error.Validation("Payment.AllocationRequired", "At least one allocation is required.");

    public static readonly Error AllocationAlreadyExists =
        Error.Conflict("Payment.AllocationAlreadyExists", "This payment already has an allocation for the specified ticket.");

    public static readonly Error AllocationExceedsPayment =
        Error.Conflict("Payment.AllocationExceedsPayment", "Payment allocations cannot exceed the payment amount.");

    public static readonly Error AllocationsMustCoverPayment =
        Error.Validation("Payment.AllocationsMustCoverPayment", "The sum of allocations must equal the payment amount.");
}
