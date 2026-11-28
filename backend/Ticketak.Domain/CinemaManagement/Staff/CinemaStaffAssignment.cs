using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.CinemaManagement.Staff;

public enum CinemaStaffRole
{
    Manager,
    Supervisor,
    Staff
}

public sealed class CinemaStaffAssignment : Entity
{
    public Guid CinemaId { get; private set; }

    public Guid UserId { get; private set; }

    public CinemaStaffRole Role { get; private set; }

    public DateTimeOffset AssignedAtUtc { get; private set; }

    public DateTimeOffset? RevokedAtUtc { get; private set; }

    public bool IsActive => !RevokedAtUtc.HasValue;

    private CinemaStaffAssignment()
    {
        // For EF Core
    }

    private CinemaStaffAssignment(
        Guid cinemaId,
        Guid userId,
        CinemaStaffRole role,
        DateTimeOffset assignedAtUtc)
    {
        CinemaId = cinemaId;
        UserId = userId;
        Role = role;
        AssignedAtUtc = assignedAtUtc.ToUniversalTime();
    }

    internal static CinemaStaffAssignment Create(
        Guid cinemaId,
        Guid userId,
        CinemaStaffRole role,
        DateTimeOffset assignedAtUtc)
    {
        return new CinemaStaffAssignment(
            cinemaId,
            userId,
            role,
            assignedAtUtc);
    }

    internal void ChangeRole(CinemaStaffRole role)
    {
        Role = role;
    }

    internal void Revoke(DateTimeOffset revokedAtUtc)
    {
        RevokedAtUtc = revokedAtUtc.ToUniversalTime();
    }
}