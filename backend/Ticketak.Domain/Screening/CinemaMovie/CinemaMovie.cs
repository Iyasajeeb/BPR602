
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Screening.CinemaMovie;

public sealed class CinemaMovie : AggregateRoot
{
    public Guid CinemaId { get; private set; }
    public Guid MovieId { get; private set; }
    public CinemaMovieStatus Status { get; private set; }
    public DateTimeOffset AddedAtUtc { get; private set; }

    private CinemaMovie() { }

    private CinemaMovie(Guid cinemaId, Guid movieId)
    {
        CinemaId = cinemaId;
        MovieId = movieId;
        Status = CinemaMovieStatus.Active;
        AddedAtUtc = DateTimeOffset.UtcNow;
    }

    public static Result<CinemaMovie> Create(Guid cinemaId, Guid movieId)
    {
        if (cinemaId == Guid.Empty)
            return Result<CinemaMovie>.Failure(CinemaMovieErrors.CinemaRequired);

        if (movieId == Guid.Empty)
            return Result<CinemaMovie>.Failure(CinemaMovieErrors.MovieRequired);

        return Result<CinemaMovie>.Success(
            new CinemaMovie(cinemaId, movieId));
    }

    public Result Activate()
    {
        if (Status == CinemaMovieStatus.Active)
            return Result.Failure(CinemaMovieErrors.AlreadyActive);

        Status = CinemaMovieStatus.Active;
        return Result.Success();
    }

    public Result Deactivate()
    {
        if (Status == CinemaMovieStatus.Inactive)
            return Result.Failure(CinemaMovieErrors.AlreadyInactive);

        Status = CinemaMovieStatus.Inactive;
        return Result.Success();
    }
}
