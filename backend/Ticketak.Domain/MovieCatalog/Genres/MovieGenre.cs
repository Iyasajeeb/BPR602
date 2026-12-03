using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.MovieCatalog.Genres;

public sealed class MovieGenre : Entity
{
    public Guid MovieId { get; private set; }

    public Guid GenreId { get; private set; }

    private MovieGenre()
    {
        // For EF Core
    }

    internal MovieGenre(Guid movieId, Guid genreId)
    {
        MovieId = movieId;
        GenreId = genreId;
    }
}