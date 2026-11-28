
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.CinemaManagement.Events;

namespace Ticketak.Domain.CinemaManagement.Cinema;

public sealed class Cinema : AggregateRoot
{
    private readonly List<CinemaOperatingHours> _operatingHours = [];

    private readonly List<CinemaOperatingException> _operatingExceptions = [];

    private readonly List<CinemaAmenity> _amenities = [];

    public Guid AreaId { get; private set; }

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public string Address { get; private set; } = null!;

    public string? PhoneNumber { get; private set; }

    public decimal? Latitude { get; private set; }

    public decimal? Longitude { get; private set; }

    public string TimeZoneId { get; private set; } = null!;

    public string? LogoUrl { get; private set; }

    public bool IsActive { get; private set; }

    public IReadOnlyCollection<CinemaOperatingHours> OperatingHours =>
        _operatingHours.AsReadOnly();

    public IReadOnlyCollection<CinemaOperatingException> OperatingExceptions =>
        _operatingExceptions.AsReadOnly();

    public IReadOnlyCollection<CinemaAmenity> Amenities =>
        _amenities.AsReadOnly();

    private Cinema()
    {
        // For EF Core
    }

    private Cinema(
        Guid areaId,
        string name,
        string? description,
        string address,
        string? phoneNumber,
        decimal? latitude,
        decimal? longitude,
        string timeZoneId,
        string? logoUrl)
    {
        AreaId = areaId;
        Name = name;
        Description = description;
        Address = address;
        PhoneNumber = phoneNumber;
        Latitude = latitude;
        Longitude = longitude;
        TimeZoneId = timeZoneId;
        LogoUrl = logoUrl;
        IsActive = true;
    }

    public static Result<Cinema> Create(
        Guid areaId,
        string name,
        string? description,
        string address,
        string? phoneNumber,
        decimal? latitude,
        decimal? longitude,
        string timeZoneId,
        string? logoUrl)
    {
        name = NormalizeRequired(name);
        address = NormalizeRequired(address);
        timeZoneId = NormalizeRequired(timeZoneId);

        if (areaId == Guid.Empty)
            return Result<Cinema>.Failure(CinemaErrors.AreaRequired);

        if (string.IsNullOrWhiteSpace(name))
            return Result<Cinema>.Failure(CinemaErrors.NameRequired);

        if (string.IsNullOrWhiteSpace(address))
            return Result<Cinema>.Failure(CinemaErrors.AddressRequired);

        if (string.IsNullOrWhiteSpace(timeZoneId))
            return Result<Cinema>.Failure(CinemaErrors.TimeZoneRequired);

        if (!AreCoordinatesValid(latitude, longitude))
            return Result<Cinema>.Failure(CinemaErrors.InvalidCoordinates);

        var cinema = new Cinema(
            areaId,
            name,
            NormalizeOptional(description),
            address,
            NormalizeOptional(phoneNumber),
            latitude,
            longitude,
            timeZoneId,
            NormalizeOptional(logoUrl));

        cinema.RaiseDomainEvent(
            new CinemaCreatedEvent(cinema.Id));

        return Result<Cinema>.Success(cinema);
    }

    public Result UpdateDetails(
        Guid areaId,
        string name,
        string? description,
        string address,
        string? phoneNumber,
        decimal? latitude,
        decimal? longitude,
        string timeZoneId,
        string? logoUrl)
    {
        name = NormalizeRequired(name);
        address = NormalizeRequired(address);
        timeZoneId = NormalizeRequired(timeZoneId);

        if (areaId == Guid.Empty)
            return Result.Failure(CinemaErrors.AreaRequired);

        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure(CinemaErrors.NameRequired);

        if (string.IsNullOrWhiteSpace(address))
            return Result.Failure(CinemaErrors.AddressRequired);

        if (string.IsNullOrWhiteSpace(timeZoneId))
            return Result.Failure(CinemaErrors.TimeZoneRequired);

        if (!AreCoordinatesValid(latitude, longitude))
            return Result.Failure(CinemaErrors.InvalidCoordinates);

        AreaId = areaId;
        Name = name;
        Description = NormalizeOptional(description);
        Address = address;
        PhoneNumber = NormalizeOptional(phoneNumber);
        Latitude = latitude;
        Longitude = longitude;
        TimeZoneId = timeZoneId;
        LogoUrl = NormalizeOptional(logoUrl);

        return Result.Success();
    }

    public Result Deactivate()
    {
        if (!IsActive)
            return Result.Failure(CinemaErrors.AlreadyInactive);

        IsActive = false;

        return Result.Success();
    }

    public Result Activate()
    {
        if (IsActive)
            return Result.Failure(CinemaErrors.AlreadyActive);

        IsActive = true;

        return Result.Success();
    }
    public Result AddOperatingHours(
    System.DayOfWeek dayOfWeek,
    TimeOnly opensAt,
    TimeOnly closesAt,
    bool isClosed = false)
    {
        if (!isClosed && opensAt == closesAt)
        {
            return Result.Failure(
                CinemaErrors.InvalidOperatingHours);
        }

        if (_operatingHours.Any(x => x.DayOfWeek == dayOfWeek))
        {
            return Result.Failure(
                CinemaErrors.OperatingHoursAlreadyExist);
        }

        _operatingHours.Add(
            CinemaOperatingHours.Create(
                Id,
                dayOfWeek,
                opensAt,
                closesAt,
                isClosed));

        return Result.Success();
    }
    public Result UpdateOperatingHours(
    System.DayOfWeek dayOfWeek,
    TimeOnly opensAt,
    TimeOnly closesAt,
    bool isClosed = false)
    {
        var existing = _operatingHours.SingleOrDefault(
            x => x.DayOfWeek == dayOfWeek);

        if (existing is null)
        {
            return Result.Failure(
                CinemaErrors.OperatingHoursNotFound);
        }

        if (!isClosed && opensAt == closesAt)
        {
            return Result.Failure(
                CinemaErrors.InvalidOperatingHours);
        }

        _operatingHours.Remove(existing);

        _operatingHours.Add(
            CinemaOperatingHours.Create(
                Id,
                dayOfWeek,
                opensAt,
                closesAt,
                isClosed));

        return Result.Success();
    }
    public Result AddClosureException(
    DateOnly date,
    string? reason)
    {
        if (_operatingExceptions.Any(x => x.Date == date))
        {
            return Result.Failure(
                CinemaErrors.OperatingExceptionAlreadyExists);
        }

        _operatingExceptions.Add(
            CinemaOperatingException.CreateClosed(
                Id,
                date,
                reason));

        return Result.Success();
    }
    public Result AddCustomHoursException(
    DateOnly date,
    TimeOnly opensAt,
    TimeOnly closesAt,
    string? reason)
    {
        if (opensAt == closesAt)
        {
            return Result.Failure(
                CinemaErrors.InvalidOperatingHours);
        }

        if (_operatingExceptions.Any(x => x.Date == date))
        {
            return Result.Failure(
                CinemaErrors.OperatingExceptionAlreadyExists);
        }

        _operatingExceptions.Add(
            CinemaOperatingException.CreateCustomHours(
                Id,
                date,
                opensAt,
                closesAt,
                reason));

        return Result.Success();
    }
    public Result RemoveOperatingException(Guid exceptionId)
    {
        var exception = _operatingExceptions.SingleOrDefault(
            x => x.Id == exceptionId);

        if (exception is null)
        {
            return Result.Failure(
                CinemaErrors.OperatingExceptionNotFound);
        }

        _operatingExceptions.Remove(exception);

        return Result.Success();
    }
    public Result<CinemaAmenity> AddAmenity(
    string name,
    string? description)
    {
        name = NormalizeRequired(name);

        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<CinemaAmenity>.Failure(
                CinemaErrors.AmenityNameRequired);
        }

        if (_amenities.Any(x =>
            string.Equals(
                x.Name,
                name,
                StringComparison.OrdinalIgnoreCase)))
        {
            return Result<CinemaAmenity>.Failure(
                CinemaErrors.AmenityAlreadyExists);
        }

        var amenity = new CinemaAmenity(
            Id,
            name,
            NormalizeOptional(description));

        _amenities.Add(amenity);

        return Result<CinemaAmenity>.Success(amenity);
    }
    public Result UpdateAmenity(
    Guid amenityId,
    string name,
    string? description)
    {
        var amenity = _amenities.SingleOrDefault(
            x => x.Id == amenityId);

        if (amenity is null)
        {
            return Result.Failure(
                CinemaErrors.AmenityNotFound);
        }

        name = NormalizeRequired(name);

        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure(
                CinemaErrors.AmenityNameRequired);
        }

        if (_amenities.Any(x =>
            x.Id != amenityId &&
            string.Equals(
                x.Name,
                name,
                StringComparison.OrdinalIgnoreCase)))
        {
            return Result.Failure(
                CinemaErrors.AmenityAlreadyExists);
        }

        amenity.Update(
            name,
            NormalizeOptional(description));

        return Result.Success();
    }
    public Result RemoveAmenity(Guid amenityId)
    {
        var amenity = _amenities.SingleOrDefault(
            x => x.Id == amenityId);

        if (amenity is null)
        {
            return Result.Failure(
                CinemaErrors.AmenityNotFound);
        }

        _amenities.Remove(amenity);

        return Result.Success();
    }
    private static bool AreCoordinatesValid(
        decimal? latitude,
        decimal? longitude)
    {
        if (latitude.HasValue != longitude.HasValue)
            return false;

        if (!latitude.HasValue)
            return true;

        return latitude.Value is >= -90 and <= 90
            && longitude!.Value is >= -180 and <= 180;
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
