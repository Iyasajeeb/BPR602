using Ticketak.Domain.Common.Events;
using Ticketak.Domain.Payments.Wallet;

namespace Ticketak.Domain.Payments.Events.Wallet;

public sealed record WalletStatusChangedEvent(
    Guid WalletId,
    Guid UserId,
    WalletStatus OldStatus,
    WalletStatus NewStatus) : DomainEvent;