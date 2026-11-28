
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.MovieCatalog;

public sealed class UserFavoriteMovie : AggregateRoot
{
    public Guid UserId { get; private set; }
    public Guid MovieId { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    private UserFavoriteMovie() { }

    private UserFavoriteMovie(Guid userId, Guid movieId)
    {
        UserId = userId;
        MovieId = movieId;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public static Result<UserFavoriteMovie> Create(
        Guid userId,
        Guid movieId)
    {
        if (userId == Guid.Empty)
            return Result<UserFavoriteMovie>.Failure(
                UserFavoriteMovieErrors.UserRequired);

        if (movieId == Guid.Empty)
            return Result<UserFavoriteMovie>.Failure(
                UserFavoriteMovieErrors.MovieRequired);

        return Result<UserFavoriteMovie>.Success(
            new UserFavoriteMovie(userId, movieId));
    }
}
