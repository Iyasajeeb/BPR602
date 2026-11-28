using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.Screening;

public sealed class ScreeningChangeHistory : Entity
{
    public Guid ScreeningId { get; private set; }

    public DateTimeOffset OldStartsAtUtc { get; private set; }
    public DateTimeOffset OldEndsAtUtc { get; private set; }

    public DateTimeOffset NewStartsAtUtc { get; private set; }
    public DateTimeOffset NewEndsAtUtc { get; private set; }

    public Guid? OldHallId { get; private set; }
    public Guid NewHallId { get; private set; }

    public string Reason { get; private set; } = null!;
    public Guid? ChangedByUserId { get; private set; }
    public DateTimeOffset ChangedAtUtc { get; private set; }

    private ScreeningChangeHistory() { }

    internal ScreeningChangeHistory(
        Guid screeningId,
        DateTimeOffset oldStartsAtUtc,
        DateTimeOffset oldEndsAtUtc,
        DateTimeOffset newStartsAtUtc,
        DateTimeOffset newEndsAtUtc,
        Guid? oldHallId,
        Guid newHallId,
        string reason,
        Guid? changedByUserId,
        DateTimeOffset changedAtUtc)
    {
        ScreeningId = screeningId;

        OldStartsAtUtc = oldStartsAtUtc.ToUniversalTime();
        OldEndsAtUtc = oldEndsAtUtc.ToUniversalTime();

        NewStartsAtUtc = newStartsAtUtc.ToUniversalTime();
        NewEndsAtUtc = newEndsAtUtc.ToUniversalTime();

        OldHallId = oldHallId;
        NewHallId = newHallId;

        Reason = reason.Trim();
        ChangedByUserId = changedByUserId;
        ChangedAtUtc = changedAtUtc.ToUniversalTime();
    }
}