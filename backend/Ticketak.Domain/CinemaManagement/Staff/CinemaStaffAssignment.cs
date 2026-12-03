using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.Staff;

public enum CinemaStaffRole
{
    Manager = 1,
    Supervisor = 2,
    Staff = 3 
}

public sealed class CinemaStaffAssignment : AggregateRoot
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

    public static Result<CinemaStaffAssignment> Create(
        Guid cinemaId,
        Guid userId,
        CinemaStaffRole role,
        DateTimeOffset? assignedAtUtc = null)
    {
        if (cinemaId == Guid.Empty)
            return Result<CinemaStaffAssignment>.Failure(
                CinemaStaffErrors.CinemaRequired);

        if (userId == Guid.Empty)
            return Result<CinemaStaffAssignment>.Failure(
                CinemaStaffErrors.UserRequired);

        if (!Enum.IsDefined(role))
            return Result<CinemaStaffAssignment>.Failure(
                CinemaStaffErrors.InvalidRole);

        var timestamp = (assignedAtUtc ?? DateTimeOffset.UtcNow)
            .ToUniversalTime();

        if (timestamp == default)
            return Result<CinemaStaffAssignment>.Failure(
                CinemaStaffErrors.InvalidTimestamp);

        return Result<CinemaStaffAssignment>.Success(
            new CinemaStaffAssignment(
                cinemaId,
                userId,
                role,
                timestamp));
    }
    public Result ChangeRole(CinemaStaffRole role)
    {
        if (!IsActive)
            return Result.Failure(
                CinemaStaffErrors.AssignmentAlreadyRevoked);

        if (!Enum.IsDefined(role))
            return Result.Failure(
                CinemaStaffErrors.InvalidRole);

        Role = role;
        return Result.Success();
    }

    public Result Revoke(DateTimeOffset? revokedAtUtc = null)
    {
        if (!IsActive)
            return Result.Failure(
                CinemaStaffErrors.AssignmentAlreadyRevoked);

        var timestamp = (revokedAtUtc ?? DateTimeOffset.UtcNow)
            .ToUniversalTime();

        if (timestamp == default || timestamp < AssignedAtUtc)
            return Result.Failure(
                CinemaStaffErrors.InvalidTimestamp);

        RevokedAtUtc = timestamp;
        return Result.Success();
    }
}