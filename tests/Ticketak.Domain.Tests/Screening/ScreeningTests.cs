
using Ticketak.Domain.Screening;

namespace Ticketak.Domain.Tests.Screening;

public class ScreeningTests
{
    private static Domain.Screening.Screening CreateScreening()
    {
        var result = Domain.Screening.Screening.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTimeOffset.UtcNow.AddDays(1),
            DateTimeOffset.UtcNow.AddDays(1).AddHours(2),
            120,
            20);

        Assert.True(result.IsSuccess);

        return result.Value;
    }

    [Fact]
    public void Create_WithValidData_ShouldCreateScheduledScreening()
    {
        var screening = CreateScreening();

        Assert.Equal(ScreeningStatus.Scheduled, screening.Status);
        Assert.Equal(120, screening.MovieDurationSnapshotMinutes);
        Assert.Equal(20, screening.PreparationIntervalMinutes);
        Assert.Single(screening.DomainEvents);
    }

    [Fact]
    public void Create_WithInvalidTimeRange_ShouldFail()
    {
        var start = DateTimeOffset.UtcNow.AddDays(1);

        var result = Domain.Screening.Screening.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            start,
            start,
            120,
            20);

        Assert.True(result.IsFailure);
        Assert.Equal(
            ScreeningErrors.InvalidTimeRange.Code,
            result.Errors.Single().Code);
    }

    [Fact]
    public void Start_ShouldChangeStatusToInProgress()
    {
        var screening = CreateScreening();

        var result = screening.Start(
            changedAtUtc: DateTimeOffset.UtcNow.AddMinutes(1));

        Assert.True(result.IsSuccess);
        Assert.Equal(ScreeningStatus.InProgress, screening.Status);
        Assert.Single(screening.StatusHistory);
    }

    [Fact]
    public void Complete_BeforeStarting_ShouldFail()
    {
        var screening = CreateScreening();

        var result = screening.Complete(
            changedAtUtc: DateTimeOffset.UtcNow.AddMinutes(1));

        Assert.True(result.IsFailure);
        Assert.Equal(ScreeningStatus.Scheduled, screening.Status);
    }

    [Fact]
    public void Complete_AfterStarting_ShouldSucceed()
    {
        var screening = CreateScreening();

        screening.Start(
            changedAtUtc: DateTimeOffset.UtcNow.AddMinutes(1));

        var result = screening.Complete(
            changedAtUtc: DateTimeOffset.UtcNow.AddMinutes(2));

        Assert.True(result.IsSuccess);
        Assert.Equal(ScreeningStatus.Completed, screening.Status);
    }

    [Fact]
    public void Cancel_WithoutReason_ShouldFail()
    {
        var screening = CreateScreening();

        var result = screening.Cancel(
            reason: " ",
            changedAtUtc: DateTimeOffset.UtcNow.AddMinutes(1));

        Assert.True(result.IsFailure);
        Assert.Equal(ScreeningStatus.Scheduled, screening.Status);
    }

    [Fact]
    public void Cancel_CompletedScreening_ShouldFail()
    {
        var screening = CreateScreening();

        screening.Start(
            changedAtUtc: DateTimeOffset.UtcNow.AddMinutes(1));

        screening.Complete(
            changedAtUtc: DateTimeOffset.UtcNow.AddMinutes(2));

        var result = screening.Cancel(
            reason: "Administrative cancellation",
            changedAtUtc: DateTimeOffset.UtcNow.AddMinutes(3));

        Assert.True(result.IsFailure);
        Assert.Equal(ScreeningStatus.Completed, screening.Status);
    }

    [Fact]
    public void AddSubtitleLanguage_ShouldRejectDuplicate()
    {
        var screening = CreateScreening();
        var languageId = Guid.NewGuid();

        var first = screening.AddSubtitleLanguage(languageId);
        var second = screening.AddSubtitleLanguage(languageId);

        Assert.True(first.IsSuccess);
        Assert.True(second.IsFailure);
        Assert.Single(screening.SubtitleLanguages);
    }

    [Fact]
    public void AddFeature_AfterStarting_ShouldFail()
    {
        var screening = CreateScreening();

        screening.Start(
            changedAtUtc: DateTimeOffset.UtcNow.AddMinutes(1));

        var result = screening.AddFeature(Guid.NewGuid());

        Assert.True(result.IsFailure);
        Assert.Empty(screening.Features);
    }
}
