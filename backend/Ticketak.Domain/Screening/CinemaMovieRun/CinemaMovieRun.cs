
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Screening.CinemaMovieRun;

public sealed class CinemaMovieRun : AggregateRoot
{
    public Guid CinemaMovieId { get; private set; }

    public DateOnly StartDate { get; private set; }
    public DateOnly PlannedEndDate { get; private set; }
    public DateOnly? ActualEndDate { get; private set; }

    public CinemaMovieRunStatus Status { get; private set; }

    private CinemaMovieRun() { }

    private CinemaMovieRun(
        Guid cinemaMovieId,
        DateOnly startDate,
        DateOnly plannedEndDate)
    {
        CinemaMovieId = cinemaMovieId;
        StartDate = startDate;
        PlannedEndDate = plannedEndDate;
        Status = CinemaMovieRunStatus.Planned;
    }

    public static Result<CinemaMovieRun> Create(
        Guid cinemaMovieId,
        DateOnly startDate,
        DateOnly plannedEndDate)
    {
        if (cinemaMovieId == Guid.Empty)
            return Result<CinemaMovieRun>.Failure(
                CinemaMovieRunErrors.CinemaMovieRequired);

        if (plannedEndDate < startDate)
            return Result<CinemaMovieRun>.Failure(
                CinemaMovieRunErrors.InvalidDateRange);

        return Result<CinemaMovieRun>.Success(
            new CinemaMovieRun(cinemaMovieId, startDate, plannedEndDate));
    }

    public Result UpdatePlannedEndDate(DateOnly plannedEndDate)
    {
        if (Status is CinemaMovieRunStatus.Completed
            or CinemaMovieRunStatus.Cancelled)
        {
            return Result.Failure(
                CinemaMovieRunErrors.CannotModifyFinishedRun);
        }

        if (plannedEndDate < StartDate)
            return Result.Failure(CinemaMovieRunErrors.InvalidDateRange);

        PlannedEndDate = plannedEndDate;
        return Result.Success();
    }

    public Result Activate()
    {
        if (Status == CinemaMovieRunStatus.Active)
            return Result.Failure(CinemaMovieRunErrors.AlreadyActive);

        if (Status == CinemaMovieRunStatus.Completed)
            return Result.Failure(CinemaMovieRunErrors.AlreadyCompleted);

        if (Status == CinemaMovieRunStatus.Cancelled)
            return Result.Failure(CinemaMovieRunErrors.AlreadyCancelled);

        Status = CinemaMovieRunStatus.Active;
        return Result.Success();
    }

    public Result Complete(DateOnly actualEndDate)
    {
        if (Status != CinemaMovieRunStatus.Active)
            return Result.Failure(
                CinemaMovieRunErrors.CannotComplete);

        if (Status == CinemaMovieRunStatus.Completed)
            return Result.Failure(CinemaMovieRunErrors.AlreadyCompleted);

        if (Status == CinemaMovieRunStatus.Cancelled)
            return Result.Failure(CinemaMovieRunErrors.CannotCompleteCancelledRun);

        if (actualEndDate < StartDate)
            return Result.Failure(CinemaMovieRunErrors.InvalidActualEndDate);

        ActualEndDate = actualEndDate;
        Status = CinemaMovieRunStatus.Completed;

        return Result.Success();
    }

    public Result Cancel()
    {
        if (Status == CinemaMovieRunStatus.Cancelled)
            return Result.Failure(CinemaMovieRunErrors.AlreadyCancelled);

        if (Status == CinemaMovieRunStatus.Completed)
            return Result.Failure(CinemaMovieRunErrors.AlreadyCompleted);

        Status = CinemaMovieRunStatus.Cancelled;
        return Result.Success();
    }
}
