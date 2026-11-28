
using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.Screening;

public sealed class ScreeningSubtitleLanguage : Entity
{
    public Guid ScreeningId { get; private set; }
    public Guid LanguageId { get; private set; }

    private ScreeningSubtitleLanguage() { }

    internal ScreeningSubtitleLanguage(Guid screeningId, Guid languageId)
    {
        ScreeningId = screeningId;
        LanguageId = languageId;
    }
}
