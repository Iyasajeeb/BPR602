using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Common.ValueObjects;

namespace Ticketak.Domain.CinemaManagement.Pricing;

public sealed class CinemaTicketPrice : AggregateRoot
{
    public Guid CinemaId { get; private set; }
    public Guid SeatCategoryId { get; private set; }

    public Money Price { get; private set; } = null!;

    public bool IsActive { get; private set; }

    private CinemaTicketPrice()
    {
    }

    private CinemaTicketPrice(
        Guid cinemaId,
        Guid seatCategoryId,
        Money price)
    {
        CinemaId = cinemaId;
        SeatCategoryId = seatCategoryId;
        Price = price;
        IsActive = true;
    }

    public static Result<CinemaTicketPrice> Create(
        Guid cinemaId,
        Guid seatCategoryId,
        Money price)
    {
        if (cinemaId == Guid.Empty)
        {
            return Result<CinemaTicketPrice>.Failure(
                CinemaTicketPriceErrors.CinemaRequired);
        }

        if (seatCategoryId == Guid.Empty)
        {
            return Result<CinemaTicketPrice>.Failure(
                CinemaTicketPriceErrors.SeatCategoryRequired);
        }

        if (price is null || price.Amount <= 0)
        {
            return Result<CinemaTicketPrice>.Failure(
                CinemaTicketPriceErrors.InvalidPrice);
        }

        return Result<CinemaTicketPrice>.Success(
            new CinemaTicketPrice(
                cinemaId,
                seatCategoryId,
                price));
    }

    public Result ChangePrice(Money price)
    {
        if (!IsActive)
        {
            return Result.Failure(
                CinemaTicketPriceErrors.CannotModifyInactive);
        }

        if (price is null || price.Amount <= 0)
        {
            return Result.Failure(
                CinemaTicketPriceErrors.InvalidPrice);
        }

        if (price.CurrencyCode != Price.CurrencyCode)
        {
            return Result.Failure(
                CinemaTicketPriceErrors.InvalidPrice);
        }

        Price = price;

        return Result.Success();
    }

    public Result Activate()
    {
        if (IsActive)
        {
            return Result.Failure(
                CinemaTicketPriceErrors.AlreadyActive);
        }

        IsActive = true;

        return Result.Success();
    }

    public Result Deactivate()
    {
        if (!IsActive)
        {
            return Result.Failure(
                CinemaTicketPriceErrors.AlreadyInactive);
        }

        IsActive = false;

        return Result.Success();
    }
}