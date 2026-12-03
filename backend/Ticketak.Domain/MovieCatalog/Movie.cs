using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.MovieCatalog.Events;
using Ticketak.Domain.MovieCatalog.Genres;
using Ticketak.Domain.MovieCatalog.People;

namespace Ticketak.Domain.MovieCatalog;

public enum MovieStatus
{
    Draft = 1,
    Published = 2,
    Archived = 3
}

public sealed class Movie : AggregateRoot
{
    private readonly List<MovieGenre> _genres = [];
    private readonly List<MoviePerson> _people = [];

    public string Title { get; private set; } = null!;

    public string? OriginalTitle { get; private set; }

    public string Synopsis { get; private set; } = null!;

    public TimeSpan Duration { get; private set; }

    public string? PosterUrl { get; private set; }

    public string? TrailerUrl { get; private set; }

    public string AgeRating { get; private set; } = null!;

    public DateOnly? ReleaseDate { get; private set; }

    public Guid OriginalLanguageId { get; private set; }

    public MovieStatus Status { get; private set; }

    public IReadOnlyCollection<MovieGenre> Genres =>
        _genres.AsReadOnly();

    public IReadOnlyCollection<MoviePerson> People =>
        _people.AsReadOnly();
    private Movie()
    {
        // For EF Core
    }

    private Movie(
        string title,
        string? originalTitle,
        string synopsis,
        TimeSpan duration,
        string? posterUrl,
        string? trailerUrl,
        string ageRating,
        DateOnly? releaseDate,
        Guid originalLanguageId)
    {
        Title = title;
        OriginalTitle = originalTitle;
        Synopsis = synopsis;
        Duration = duration;
        PosterUrl = posterUrl;
        TrailerUrl = trailerUrl;
        AgeRating = ageRating;
        ReleaseDate = releaseDate;
        OriginalLanguageId = originalLanguageId;
        Status = MovieStatus.Draft;
    }

    public static Result<Movie> Create(
        string title,
        string? originalTitle,
        string synopsis,
        TimeSpan duration,
        string? posterUrl,
        string? trailerUrl,
        string ageRating,
        DateOnly? releaseDate,
        Guid originalLanguageId)
    {
        title = NormalizeRequired(title);
        synopsis = NormalizeRequired(synopsis);
        ageRating = NormalizeRequired(ageRating);

        if (string.IsNullOrWhiteSpace(title))
            return Result<Movie>.Failure(MovieErrors.TitleRequired);

        if (string.IsNullOrWhiteSpace(synopsis))
            return Result<Movie>.Failure(MovieErrors.SynopsisRequired);

        if (duration <= TimeSpan.Zero)
            return Result<Movie>.Failure(MovieErrors.InvalidDuration);

        if (originalLanguageId == Guid.Empty)
            return Result<Movie>.Failure(
                MovieErrors.OriginalLanguageRequired);

        if (string.IsNullOrWhiteSpace(ageRating))
            return Result<Movie>.Failure(
                MovieErrors.InvalidAgeRating);

        var movie = new Movie(
            title,
            NormalizeOptional(originalTitle),
            synopsis,
            duration,
            NormalizeOptional(posterUrl),
            NormalizeOptional(trailerUrl),
            ageRating,
            releaseDate,
            originalLanguageId);

        return Result<Movie>.Success(movie);
    }

    public Result UpdateDetails(
        string title,
        string? originalTitle,
        string synopsis,
        TimeSpan duration,
        string? posterUrl,
        string? trailerUrl,
        string ageRating,
        DateOnly? releaseDate,
        Guid originalLanguageId)
    {
        if (Status == MovieStatus.Archived)
            return Result.Failure(MovieErrors.Archived);

        title = NormalizeRequired(title);
        synopsis = NormalizeRequired(synopsis);
        ageRating = NormalizeRequired(ageRating);

        if (string.IsNullOrWhiteSpace(title))
            return Result.Failure(MovieErrors.TitleRequired);

        if (string.IsNullOrWhiteSpace(synopsis))
            return Result.Failure(MovieErrors.SynopsisRequired);

        if (duration <= TimeSpan.Zero)
            return Result.Failure(MovieErrors.InvalidDuration);

        if (originalLanguageId == Guid.Empty)
            return Result.Failure(
                MovieErrors.OriginalLanguageRequired);

        if (string.IsNullOrWhiteSpace(ageRating))
            return Result.Failure(
                MovieErrors.InvalidAgeRating);

        Title = title;
        OriginalTitle = NormalizeOptional(originalTitle);
        Synopsis = synopsis;
        Duration = duration;
        PosterUrl = NormalizeOptional(posterUrl);
        TrailerUrl = NormalizeOptional(trailerUrl);
        AgeRating = ageRating;
        ReleaseDate = releaseDate;
        OriginalLanguageId = originalLanguageId;

        return Result.Success();
    }

    public Result Publish()
    {
        if (Status == MovieStatus.Archived)
            return Result.Failure(MovieErrors.Archived);

        if (Status == MovieStatus.Published)
            return Result.Failure(MovieErrors.AlreadyPublished);

        Status = MovieStatus.Published;

        RaiseDomainEvent(
            new MoviePublishedEvent(Id));

        return Result.Success();
    }

    public Result Archive()
    {
        if (Status == MovieStatus.Archived)
            return Result.Failure(MovieErrors.Archived);

        Status = MovieStatus.Archived;

        return Result.Success();
    }
    public Result AddGenre(Guid genreId)
    {
        if (Status == MovieStatus.Archived)
            return Result.Failure(MovieErrors.Archived);

        if (genreId == Guid.Empty)
            return Result.Failure(MovieErrors.GenreIdRequired);

        if (_genres.Any(x => x.GenreId == genreId))
            return Result.Failure(MovieErrors.GenreAlreadyAssigned);

        _genres.Add(new MovieGenre(Id, genreId));

        return Result.Success();
    }

    public Result RemoveGenre(Guid genreId)
    {
        if (Status == MovieStatus.Archived)
            return Result.Failure(MovieErrors.Archived);

        var genre = _genres.FirstOrDefault(x => x.GenreId == genreId);

        if (genre is null)
            return Result.Failure(MovieErrors.GenreNotAssigned);

        _genres.Remove(genre);

        return Result.Success();
    }

    public Result AddPerson(
        Guid personId,
        MoviePersonRole role,
        string? characterName = null,
        int? displayOrder = null)
    {
        if (Status == MovieStatus.Archived)
            return Result.Failure(MovieErrors.Archived);

        if (personId == Guid.Empty)
            return Result.Failure(MovieErrors.PersonIdRequired);

        if (!Enum.IsDefined(role))
            return Result.Failure(MovieErrors.InvalidPersonRole);

        if (displayOrder < 0)
            return Result.Failure(MovieErrors.InvalidDisplayOrder);

        if (_people.Any(x => x.PersonId == personId && x.Role == role))
            return Result.Failure(MovieErrors.PersonAlreadyAssigned);

        _people.Add(new MoviePerson(
            Id,
            personId,
            role,
            characterName,
            displayOrder));

        return Result.Success();
    }
    public Result RemovePerson(Guid personId, MoviePersonRole role)
    {
        if (Status == MovieStatus.Archived)
            return Result.Failure(MovieErrors.Archived);

        var person = _people.FirstOrDefault(
            x => x.PersonId == personId && x.Role == role);

        if (person is null)
            return Result.Failure(MovieErrors.PersonNotAssigned);

        _people.Remove(person);

        return Result.Success();
    }
    public Result UpdatePersonCredit(
    Guid personId,
    MoviePersonRole role,
    string? characterName,
    int displayOrder)
    {
        if (Status == MovieStatus.Archived)
            return Result.Failure(MovieErrors.AlreadyArchived);

        if (personId == Guid.Empty)
            return Result.Failure(MovieErrors.PersonIdRequired);

        if (!Enum.IsDefined(role))
            return Result.Failure(MovieErrors.InvalidPersonRole);

        if (displayOrder < 0)
            return Result.Failure(MovieErrors.InvalidDisplayOrder);

        var person = _people.FirstOrDefault(x =>
            x.PersonId == personId && x.Role == role);

        if (person is null)
            return Result.Failure(MovieErrors.PersonNotAssigned);

        person.UpdateCredit(characterName, displayOrder);

        return Result.Success();
    }
    private static string NormalizeRequired(string? value)
    {
        return value?.Trim() ?? string.Empty;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}