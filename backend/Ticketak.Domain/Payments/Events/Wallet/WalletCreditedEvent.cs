using Ticketak.Domain.Common.Events;
using Ticketak.Domain.Common.ValueObjects;
using Ticketak.Domain.Payments.Wallet;

namespace Ticketak.Domain.Payments.Events.Wallet;

public sealed record WalletCreditedEvent(
    Guid WalletId,
    Guid UserId,
    Guid TransactionId,
    WalletTransactionType TransactionType,
    Money Amount,
    Money NewBalance) : DomainEvent;