using Ticketak.Domain.Common.Events;
using Ticketak.Domain.Common.ValueObjects;
using Ticketak.Domain.Payments.Refund;

namespace Ticketak.Domain.Payments.Events.Refund;

public sealed record RefundSucceededEvent(
    Guid RefundId,
    Guid UserId,
    Guid PaymentId,
    Guid PaymentAllocationId,
    Guid TicketId,
    Money Amount,
    RefundDestination Destination) : DomainEvent;