using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.CinemaManagement.Halls;

public sealed class HallFeatureAssignment : Entity
{
    public Guid HallId { get; private set; }
    public Guid HallFeatureId { get; private set; }

    public DateTimeOffset AssignedAtUtc { get; private set; }
    public DateTimeOffset? RemovedAtUtc { get; private set; }

    public bool IsActive => RemovedAtUtc is null;

    private HallFeatureAssignment()
    {
    }

    private HallFeatureAssignment(
        Guid hallId,
        Guid hallFeatureId,
        DateTimeOffset assignedAtUtc)
    {
        HallId = hallId;
        HallFeatureId = hallFeatureId;
        AssignedAtUtc = assignedAtUtc;
    }

    internal static HallFeatureAssignment Create(
        Guid hallId,
        Guid hallFeatureId,
        DateTimeOffset assignedAtUtc)
    {
        return new HallFeatureAssignment(
            hallId,
            hallFeatureId,
            assignedAtUtc);
    }

    internal void Reactivate(DateTimeOffset assignedAtUtc)
    {
        AssignedAtUtc = assignedAtUtc;
        RemovedAtUtc = null;
    }

    internal void Remove(DateTimeOffset removedAtUtc)
    {
        RemovedAtUtc = removedAtUtc;
    }
}