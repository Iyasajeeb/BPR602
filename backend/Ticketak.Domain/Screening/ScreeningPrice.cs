
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.ValueObjects;

namespace Ticketak.Domain.Screening;

public sealed class ScreeningPrice : Entity
{
    public Guid ScreeningId { get; private set; }
    public Guid SeatCategoryId { get; private set; }
    public Money Price { get; private set; } = null!;

    private ScreeningPrice() { }

    internal ScreeningPrice(
        Guid screeningId,
        Guid seatCategoryId,
        Money price)
    {
        ScreeningId = screeningId;
        SeatCategoryId = seatCategoryId;
        Price = price;
    }

    internal void UpdatePrice(Money price)
    {
        Price = price;
    }
}
