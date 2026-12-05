using Ticketak.Domain.Common.Events;
using Ticketak.Domain.Common.ValueObjects;

namespace Ticketak.Domain.Payments.Events.Wallet;

public sealed record WalletDebitedEvent(
    Guid WalletId,
    Guid UserId,
    Guid TransactionId,
    Guid PaymentId,
    Money Amount,
    Money NewBalance) : DomainEvent;