namespace Ticketak.Domain.Payments.Refund;

public enum RefundStatus
{
    Pending = 1,
    Processing = 2,
    Succeeded = 3,
    Failed = 4,
    Cancelled = 5
}