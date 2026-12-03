using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Common.ValueObjects;
using Ticketak.Domain.Screening.Events;

namespace Ticketak.Domain.Screening;

public sealed class Screening : AggregateRoot
{
    private readonly List<ScreeningSubtitleLanguage> _subtitleLanguages = [];
    private readonly List<ScreeningFeature> _features = [];
    private readonly List<ScreeningPrice> _prices = [];
    private readonly List<ScreeningStatusHistory> _statusHistory = [];
    private readonly List<ScreeningChangeHistory> _changeHistory = [];


    public Guid CinemaMovieRunId { get; private set; }
    public Guid CinemaId { get; private set; }
    public Guid HallId { get; private set; }
    public Guid HallLayoutId { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset StartsAtUtc { get; private set; }
    public DateTimeOffset EndsAtUtc { get; private set; }

    public int MovieDurationSnapshotMinutes { get; private set; }
    public int PreparationIntervalMinutes { get; private set; }

    public ScreeningStatus Status { get; private set; }
    public IReadOnlyCollection<ScreeningSubtitleLanguage> SubtitleLanguages =>
      _subtitleLanguages.AsReadOnly();
    public IReadOnlyCollection<ScreeningFeature> Features =>
        _features.AsReadOnly();
    public IReadOnlyCollection<ScreeningPrice> Prices =>
        _prices.AsReadOnly();
    public IReadOnlyCollection<ScreeningStatusHistory> StatusHistory =>
    _statusHistory.AsReadOnly();
    public IReadOnlyCollection<ScreeningChangeHistory> ChangeHistory =>
        _changeHistory.AsReadOnly();
    private bool CanModifyConfiguration() =>
       Status == ScreeningStatus.Scheduled;
    private Screening() { }

    private Screening(
        Guid cinemaMovieRunId,
        Guid cinemaId,
        Guid hallId,
        Guid hallLayoutId,
        DateTimeOffset startsAtUtc,
        DateTimeOffset endsAtUtc,
        int movieDurationSnapshotMinutes,
        int preparationIntervalMinutes)
    {
        CinemaMovieRunId = cinemaMovieRunId;
        CinemaId = cinemaId;
        HallId = hallId;
        HallLayoutId = hallLayoutId;

        CreatedAtUtc = DateTimeOffset.UtcNow;
        StartsAtUtc = startsAtUtc;
        EndsAtUtc = endsAtUtc;

        MovieDurationSnapshotMinutes = movieDurationSnapshotMinutes;
        PreparationIntervalMinutes = preparationIntervalMinutes;

        Status = ScreeningStatus.Scheduled;
    }

    public static Result<Screening> Create(
        Guid cinemaMovieRunId,
        Guid cinemaId,
        Guid hallId,
        Guid hallLayoutId,
        DateTimeOffset startsAt,
        DateTimeOffset endsAt,
        int movieDurationSnapshotMinutes,
        int preparationIntervalMinutes)
    {
        if (cinemaMovieRunId == Guid.Empty)
            return Result<Screening>.Failure(
                ScreeningErrors.CinemaMovieRunRequired);

        if (cinemaId == Guid.Empty)
            return Result<Screening>.Failure(
                ScreeningErrors.CinemaRequired);

        if (hallId == Guid.Empty)
            return Result<Screening>.Failure(
                ScreeningErrors.HallRequired);

        if (hallLayoutId == Guid.Empty)
            return Result<Screening>.Failure(
                ScreeningErrors.HallLayoutRequired);

        if (endsAt <= startsAt)
            return Result<Screening>.Failure(
                ScreeningErrors.InvalidTimeRange);

        if (movieDurationSnapshotMinutes <= 0)
            return Result<Screening>.Failure(
                ScreeningErrors.InvalidMovieDuration);

        if (preparationIntervalMinutes < 0)
            return Result<Screening>.Failure(
                ScreeningErrors.InvalidPreparationInterval);

        var screening = new Screening(
            cinemaMovieRunId,
            cinemaId,
            hallId,
            hallLayoutId,
            startsAt.ToUniversalTime(),
            endsAt.ToUniversalTime(),
            movieDurationSnapshotMinutes,
            preparationIntervalMinutes);

        screening.RaiseDomainEvent(
            new ScreeningScheduledEvent(
                screening.Id,
                screening.CinemaMovieRunId,
                screening.HallId,
                screening.StartsAtUtc));

        return Result<Screening>.Success(screening);
    }
    public Result Start(
       Guid? changedByUserId = null,
       DateTimeOffset? changedAtUtc = null)
    {
        if (Status != ScreeningStatus.Scheduled)
            return Result.Failure(ScreeningErrors.CannotStart);

        var timestamp = changedAtUtc ?? DateTimeOffset.UtcNow;

        var historyResult = ValidateHistoryInput(changedByUserId, timestamp);
        if (historyResult.IsFailure)
            return historyResult;

        AddStatusHistory(
            ScreeningStatus.Scheduled,
            ScreeningStatus.InProgress,
            changedByUserId,
            null,
            timestamp);

        Status = ScreeningStatus.InProgress;

        return Result.Success();
    }

    public Result Complete(
        Guid? changedByUserId = null,
        DateTimeOffset? changedAtUtc = null)
    {
        if (Status != ScreeningStatus.InProgress)
            return Result.Failure(ScreeningErrors.CannotComplete);

        var timestamp = changedAtUtc ?? DateTimeOffset.UtcNow;

        var historyResult = ValidateHistoryInput(changedByUserId, timestamp);
        if (historyResult.IsFailure)
            return historyResult;

        AddStatusHistory(
            ScreeningStatus.InProgress,
            ScreeningStatus.Completed,
            changedByUserId,
            null,
            timestamp);

        Status = ScreeningStatus.Completed;

        return Result.Success();
    }

    public Result Cancel(
    Guid? changedByUserId = null,
    string? reason = null,
    DateTimeOffset? changedAtUtc = null)
    {
        if (Status == ScreeningStatus.Cancelled)
            return Result.Failure(ScreeningErrors.AlreadyCancelled);

        if (Status == ScreeningStatus.Completed)
            return Result.Failure(ScreeningErrors.CannotCancelCompleted);

        if (Status == ScreeningStatus.InProgress)
            return Result.Failure(ScreeningErrors.CannotCancelInProgress);
        
        if (string.IsNullOrWhiteSpace(reason))
            return Result.Failure(ScreeningErrors.InvalidChangeReason);

        var timestamp = changedAtUtc ?? DateTimeOffset.UtcNow;

        var historyResult = ValidateHistoryInput(changedByUserId, timestamp);

        if (historyResult.IsFailure)
            return historyResult;

        AddStatusHistory(
            ScreeningStatus.Scheduled,
            ScreeningStatus.Cancelled,
            changedByUserId,
            reason,
            timestamp);

        Status = ScreeningStatus.Cancelled;

        RaiseDomainEvent(
            new ScreeningCancelledEvent(Id, CinemaMovieRunId));

        return Result.Success();
    }
    public Result Reschedule(
    DateTimeOffset newStartsAtUtc,
    DateTimeOffset newEndsAtUtc,
    Guid newHallId,
    Guid newHallLayoutId,
    string reason,
    Guid? changedByUserId,
    DateTimeOffset changedAtUtc)
    {
        if (Status != ScreeningStatus.Scheduled)
            return Result.Failure(ScreeningErrors.CannotModifyFinishedScreening);

        if (newHallId == Guid.Empty)
            return Result.Failure(ScreeningErrors.HallRequired);

        if (newHallLayoutId == Guid.Empty)
            return Result.Failure(ScreeningErrors.HallLayoutRequired);

        if (newEndsAtUtc <= newStartsAtUtc)
            return Result.Failure(ScreeningErrors.InvalidTimeRange);

        if (string.IsNullOrWhiteSpace(reason))
            return Result.Failure(ScreeningErrors.InvalidChangeReason);

        var validation = ValidateHistoryInput(changedByUserId, changedAtUtc);
        if (validation.IsFailure)
            return validation;

        var startsAt = newStartsAtUtc.ToUniversalTime();
        var endsAt = newEndsAtUtc.ToUniversalTime();

        var hasChanges =
            startsAt != StartsAtUtc ||
            endsAt != EndsAtUtc ||
            newHallId != HallId ||
            newHallLayoutId != HallLayoutId;

        if (!hasChanges)
            return Result.Failure(ScreeningErrors.NoChangesDetected);

        var history = new ScreeningChangeHistory(
                Id,
                StartsAtUtc,
                EndsAtUtc,
                startsAt,
                endsAt,
                HallId,
                newHallId,
                HallLayoutId,
                newHallLayoutId,
                reason.Trim(),
                changedByUserId,
                changedAtUtc.ToUniversalTime());

        _changeHistory.Add(history);

        RaiseDomainEvent(new ScreeningRescheduledEvent(
                Id,
                CinemaMovieRunId,
                history.OldHallId ?? HallId,
                newHallId,
                startsAt,
                endsAt));

        StartsAtUtc = startsAt;
        EndsAtUtc = endsAt;
        HallId = newHallId;
        HallLayoutId = newHallLayoutId;



        return Result.Success();
    }
    public Result AddSubtitleLanguage(Guid languageId)
    {
        if (!CanModifyConfiguration())
            return Result.Failure(ScreeningErrors.CannotModifyConfiguration);

        if (languageId == Guid.Empty)
            return Result.Failure(ScreeningErrors.LanguageRequired);

        if (_subtitleLanguages.Any(x => x.LanguageId == languageId))
            return Result.Failure(ScreeningErrors.LanguageAlreadyAdded);

        _subtitleLanguages.Add(
            new ScreeningSubtitleLanguage(Id, languageId));

        return Result.Success();
    }
    public Result RemoveSubtitleLanguage(Guid languageId)
    {
        if (!CanModifyConfiguration())
            return Result.Failure(ScreeningErrors.CannotModifyConfiguration);

        var language = _subtitleLanguages
            .FirstOrDefault(x => x.LanguageId == languageId);

        if (language is null)
            return Result.Failure(ScreeningErrors.LanguageNotFound);

        _subtitleLanguages.Remove(language);

        return Result.Success();
    }
    public Result AddFeature(Guid hallFeatureId)
    {
        if (!CanModifyConfiguration())
            return Result.Failure(ScreeningErrors.CannotModifyConfiguration);

        if (hallFeatureId == Guid.Empty)
            return Result.Failure(ScreeningErrors.HallFeatureRequired);

        if (_features.Any(x => x.HallFeatureId == hallFeatureId))
            return Result.Failure(ScreeningErrors.FeatureAlreadyAdded);

        _features.Add(new ScreeningFeature(Id, hallFeatureId));

        return Result.Success();
    }
    public Result RemoveFeature(Guid hallFeatureId)
    {
        if (!CanModifyConfiguration())
            return Result.Failure(ScreeningErrors.CannotModifyConfiguration);

        var feature = _features
            .FirstOrDefault(x => x.HallFeatureId == hallFeatureId);

        if (feature is null)
            return Result.Failure(ScreeningErrors.FeatureNotFound);

        _features.Remove(feature);

        return Result.Success();
    }
    public Result SetPrice(Guid seatCategoryId, Money price)
    {
        if (!CanModifyConfiguration())
            return Result.Failure(ScreeningErrors.CannotModifyConfiguration);

        if (seatCategoryId == Guid.Empty)
            return Result.Failure(ScreeningErrors.SeatCategoryRequired);

        ArgumentNullException.ThrowIfNull(price);

        if (!price.IsPositive)
            return Result.Failure(ScreeningErrors.InvalidPrice);

        var existingPrice = _prices
            .FirstOrDefault(x => x.SeatCategoryId == seatCategoryId);

        if (existingPrice is null)
        {
            _prices.Add(new ScreeningPrice(Id, seatCategoryId, price));
        }
        else
        {
            existingPrice.UpdatePrice(price);
        }

        return Result.Success();
    }
    public Result RemovePrice(Guid seatCategoryId)
    {
        if (!CanModifyConfiguration())
            return Result.Failure(ScreeningErrors.CannotModifyConfiguration);

        var price = _prices
            .FirstOrDefault(x => x.SeatCategoryId == seatCategoryId);

        if (price is null)
            return Result.Failure(ScreeningErrors.PriceNotFound);

        _prices.Remove(price);

        return Result.Success();
    }
    private Result ValidateHistoryInput(
    Guid? changedByUserId,
    DateTimeOffset changedAtUtc)
    {
        if (changedByUserId == Guid.Empty)
            return Result.Failure(ScreeningErrors.InvalidChangedByUser);

        if (changedAtUtc == default)
            return Result.Failure(ScreeningErrors.InvalidChangeTimestamp);

        var timestamp = changedAtUtc.ToUniversalTime();

        if (timestamp < CreatedAtUtc)
            return Result.Failure(ScreeningErrors.InvalidChangeTimestamp);

        var latestStatusChange = _statusHistory
            .Select(x => (DateTimeOffset?)x.ChangedAtUtc)
            .Max();

        var latestConfigurationChange = _changeHistory
            .Select(x => (DateTimeOffset?)x.ChangedAtUtc)
            .Max();

        var latestChange = new[]
        {
        latestStatusChange,
        latestConfigurationChange
    }
        .Where(x => x.HasValue)
        .Select(x => x!.Value)
        .DefaultIfEmpty(CreatedAtUtc)
        .Max();

        if (timestamp < latestChange)
            return Result.Failure(ScreeningErrors.InvalidChangeTimestamp);

        return Result.Success();
    }

    private void AddStatusHistory(
        ScreeningStatus oldStatus,
        ScreeningStatus newStatus,
        Guid? changedByUserId,
        string? reason,
        DateTimeOffset changedAtUtc)
    {
        _statusHistory.Add(
            new ScreeningStatusHistory(
                Id,
                oldStatus,
                newStatus,
                changedByUserId,
                reason,
                changedAtUtc));
    }

}
