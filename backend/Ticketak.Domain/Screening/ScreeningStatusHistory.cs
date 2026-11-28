using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.Screening;

public sealed class ScreeningStatusHistory : Entity
{
    public Guid ScreeningId { get; private set; }

    public ScreeningStatus OldStatus { get; private set; }
    public ScreeningStatus NewStatus { get; private set; }

    public Guid? ChangedByUserId { get; private set; }
    public string? Reason { get; private set; }
    public DateTimeOffset ChangedAtUtc { get; private set; }

    private ScreeningStatusHistory() { }

    internal ScreeningStatusHistory(
        Guid screeningId,
        ScreeningStatus oldStatus,
        ScreeningStatus newStatus,
        Guid? changedByUserId,
        string? reason,
        DateTimeOffset changedAtUtc)
    {
        ScreeningId = screeningId;
        OldStatus = oldStatus;
        NewStatus = newStatus;
        ChangedByUserId = changedByUserId;
        Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        ChangedAtUtc = changedAtUtc.ToUniversalTime();
    }
}