using System.Drawing;
using Shared.Abstraction;
using Shared.Enums;
using Shared.Results;

namespace CarService.Domain.Entities;

public class CarEntity : IEntity
{
    private CarEntity(Guid id, Guid categoryId, Guid specificationId, Guid? tariffId, Guid? telematicsDeviceId, CarStatusEnum status,
        string vin, string licensePlate, string? locationText, Point? location, decimal fuelLevel, decimal? mileageKm,
        Guid? imageFileId, DateTimeOffset createdAt, DateTimeOffset? updatedAt)
    {
        Id = id;
        CategoryId = categoryId;
        SpecificationId = specificationId;
        TariffId = tariffId;
        TelematicsDeviceId = telematicsDeviceId;
        Status = status;
        Vin = vin;
        LicensePlate = licensePlate;
        LocationText = locationText;
        Location = location;
        FuelLevel = fuelLevel;
        MileageKm = mileageKm;
        ImageFileId = imageFileId;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; private set; }
    public Guid CategoryId { get; private set; }
    public Guid SpecificationId { get; private set; }
    public Guid? TariffId { get; private set; }
    public Guid? TelematicsDeviceId { get; private set; }
    public CarStatusEnum Status { get; private set; }
    public string Vin { get; private set; }
    public string LicensePlate { get; private set; }
    public string? LocationText { get; private set; }
    public Point? Location { get; private set; }
    public decimal FuelLevel { get; private set; }
    public decimal? MileageKm { get; private set; }
    public Guid? ImageFileId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public static Result<CarEntity> Create(
        Guid categoryId,
        Guid specificationId,
        Guid? tariffId,
        CarStatusEnum status,
        string vin,
        string licensePlate,
        decimal fuelLevel, 
        decimal? mileageKm,
        Guid? imageFileId
    )
    {
        var errors = new List<string>();

        if (categoryId == Guid.Empty)
        {
            errors.Add("categoryId must not be empty.");
        }

        if (specificationId == Guid.Empty)
        {
            errors.Add("specificationId must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(vin))
        {
            errors.Add("vin must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(licensePlate))
        {
            errors.Add("licensePlate must not be empty.");
        }

        if (fuelLevel is < 0 or > 100)
        {
            errors.Add("fuelLevel must be greater than 0 and less than 100.");
        }

        if (mileageKm is < 0)
        {
            errors.Add("mileageKm must be greater than 0.");
        }

        if (errors.Count > 0)
        {
            return Result<CarEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        var car = new CarEntity(
            Guid.NewGuid(),
            categoryId,
            specificationId,
            tariffId,
            null,
            status,
            vin,
            licensePlate,
            null,
            null,
            fuelLevel,
            mileageKm,
            imageFileId,
            DateTimeOffset.UtcNow,
            null);

        return Result<CarEntity>.Success(car);
    }

    public Result ChangeCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "categoryId must not be empty"));
        }

        CategoryId = categoryId;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }
    
    public Result ChangeSpecification(Guid specificationId)
    {
        if (specificationId == Guid.Empty)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "specificationId must not be empty"));
        }

        SpecificationId = specificationId;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }
    
    public Result AssignTariff(Guid? tariffId)
    {
        if (tariffId == Guid.Empty)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "tariffId must not be empty"));
        }

        TariffId = tariffId;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }
    
    public Result AssignTelematicsDevice(Guid? telematicsDeviceId)
    {
        if (telematicsDeviceId == Guid.Empty)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "telematicsDeviceId must not be empty"));
        }

        TelematicsDeviceId = telematicsDeviceId;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    public void ChangeStatus(CarStatusEnum status)
    {
        if (Status == status)
        {
            return;
        }

        Status = status;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
    
    public Result UpdateRegistration(string vin, string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(vin))
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "vin must not be empty"));
        }

        if (string.IsNullOrWhiteSpace(licensePlate))
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "licensePlate must not be empty"));
        }

        Vin = vin;
        LicensePlate = licensePlate;
        UpdatedAt = DateTimeOffset.UtcNow;
        
        return Result.Success();
    }
    
    public Result UpdateLocation(string? locationText, Point? location)
    {
        if (locationText is not null && string.IsNullOrWhiteSpace(locationText))
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "locationText must not be empty"));
        }

        if (location == Point.Empty)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "location must not be empty"));
        }

        LocationText = locationText;
        Location = location;
        UpdatedAt = DateTimeOffset.UtcNow;
        
        return Result.Success();
    }
    
    public Result UpdateFuelLevel(decimal fuelLevel)
    {
        if (fuelLevel is < 0 or > 100)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "fuelLevel must be greater than 0 and less than 100."));
        }
        
        FuelLevel  = fuelLevel;
        UpdatedAt = DateTimeOffset.UtcNow;
        
        return Result.Success();
    }

    public Result UpdateMileage(decimal? mileageKm)
    {
        if (mileageKm is < 0)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "mileageKm must be greater than 0."));
        }

        MileageKm = mileageKm;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }
}
