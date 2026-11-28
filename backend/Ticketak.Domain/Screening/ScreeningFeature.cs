
using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.Screening;

public sealed class ScreeningFeature : Entity
{
    public Guid ScreeningId { get; private set; }
    public Guid HallFeatureId { get; private set; }

    private ScreeningFeature() { }

    internal ScreeningFeature(Guid screeningId, Guid hallFeatureId)
    {
        ScreeningId = screeningId;
        HallFeatureId = hallFeatureId;
    }
}
