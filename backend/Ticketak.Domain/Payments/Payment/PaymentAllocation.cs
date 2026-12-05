
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.ValueObjects;

namespace Ticketak.Domain.Payments.Payment;

public sealed class PaymentAllocation : Entity
{
    public Guid PaymentId { get; private set; }

    public Guid TicketId { get; private set; }

    public Money Amount { get; private set; } = null!;

    private PaymentAllocation()
    {
    }

    internal PaymentAllocation(
        Guid paymentId,
        Guid ticketId,
        Money amount)
    {
        PaymentId = paymentId;
        TicketId = ticketId;
        Amount = amount;
    }
}
