using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.Halls.Seats;

public sealed class Seat : Entity
{
    public Guid SeatCategoryId { get; private set; }

    public string SeatCode { get; private set; } = null!;

    public bool IsActive { get; private set; }

    private Seat()
    {
        // For EF Core
    }

    private Seat(Guid seatCategoryId, string seatCode)
    {
        SeatCategoryId = seatCategoryId;
        SeatCode = seatCode;
        IsActive = true;
    }

    internal static Result<Seat> Create(
        Guid seatCategoryId,
        string seatCode)
    {
        seatCode = NormalizeCode(seatCode);

        if (seatCategoryId == Guid.Empty)
        {
            return Result<Seat>.Failure(
                SeatErrors.CategoryRequired);
        }

        if (string.IsNullOrWhiteSpace(seatCode))
        {
            return Result<Seat>.Failure(
                SeatErrors.CodeRequired);
        }

        return Result<Seat>.Success(
            new Seat(seatCategoryId, seatCode));
    }

    internal Result ChangeCategory(Guid seatCategoryId)
    {
        if (seatCategoryId == Guid.Empty)
        {
            return Result.Failure(
                SeatErrors.CategoryRequired);
        }

        SeatCategoryId = seatCategoryId;

        return Result.Success();
    }

    internal Result Deactivate()
    {
        if (!IsActive)
        {
            return Result.Failure(
                SeatErrors.AlreadyInactive);
        }

        IsActive = false;

        return Result.Success();
    }

    internal Result Activate()
    {
        if (IsActive)
        {
            return Result.Failure(
                SeatErrors.AlreadyActive);
        }

        IsActive = true;

        return Result.Success();
    }

    private static string NormalizeCode(string? seatCode)
    {
        return seatCode?.Trim().ToUpperInvariant()
            ?? string.Empty;
    }
}
