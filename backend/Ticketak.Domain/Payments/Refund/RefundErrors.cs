
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Payments.Refund;

public static class RefundErrors
{
    public static readonly Error UserRequired =
        Error.Validation("Refund.UserRequired", "User ID is required.");

    public static readonly Error PaymentRequired =
        Error.Validation("Refund.PaymentRequired", "Payment ID is required.");

    public static readonly Error AllocationRequired =
        Error.Validation("Refund.AllocationRequired", "Payment allocation ID is required.");

    public static readonly Error TicketRequired =
        Error.Validation("Refund.TicketRequired", "Ticket ID is required.");

    public static readonly Error InvalidAmount =
        Error.Validation("Refund.InvalidAmount", "Refund amount must be greater than zero.");

    public static readonly Error ExceedsAllocation =
        Error.Conflict("Refund.ExceedsAllocation", "Refund amount cannot exceed the original allocation amount.");

    public static readonly Error InvalidDestination =
        Error.Validation("Refund.InvalidDestination", "Refund destination is invalid.");

    public static readonly Error IdempotencyKeyRequired =
        Error.Validation("Refund.IdempotencyKeyRequired", "An idempotency key is required.");

    public static readonly Error InvalidTimestamp =
        Error.Validation("Refund.InvalidTimestamp", "The supplied timestamp is invalid.");

    public static readonly Error CannotStartProcessing =
        Error.Conflict("Refund.CannotStartProcessing", "Refund cannot enter processing in its current state.");

    public static readonly Error CannotComplete =
        Error.Conflict("Refund.CannotComplete", "Refund cannot succeed in its current state.");

    public static readonly Error CannotFail =
        Error.Conflict("Refund.CannotFail", "Refund cannot fail in its current state.");

    public static readonly Error CannotCancel =
        Error.Conflict("Refund.CannotCancel", "Refund cannot be cancelled in its current state.");

    public static readonly Error ProviderReferenceRequired =
        Error.Validation("Refund.ProviderReferenceRequired", "Provider reference is required.");

    public static readonly Error FailureReasonRequired =
        Error.Validation("Refund.FailureReasonRequired", "A failure reason is required.");

    public static readonly Error CurrencyMismatch =
        Error.Validation("Refund.CurrencyMismatch", "Refund currency must match the original allocation currency.");
}
