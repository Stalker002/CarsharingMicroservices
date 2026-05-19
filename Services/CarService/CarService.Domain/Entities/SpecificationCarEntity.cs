using Shared.Abstraction;
using Shared.Enums;
using Shared.Results;

namespace CarService.Domain.Entities;

public class SpecificationCarEntity : IEntity
{
    private SpecificationCarEntity(Guid id, string brand, string model, int year, string? color,
        SpecificationCarFuelType fuelType, int? seats, int? enginePowerHp, string? description, DateTimeOffset createdAt)
    {
        Id = id;
        Brand = brand;
        Model = model;
        Year = year;
        Color = color;
        FuelType = fuelType;
        Seats = seats;
        EnginePowerHp = enginePowerHp;
        Description = description;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public string Brand { get; private set; }
    public string Model { get; private set; }
    public int Year { get; private set; }
    public string? Color { get; private set; }
    public SpecificationCarFuelType FuelType { get; private set; }
    public int? Seats { get; private set; }
    public int? EnginePowerHp { get; private set; }
    public string? Description { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Result<SpecificationCarEntity> Create(
        string brand, string model, int year, string? color, SpecificationCarFuelType fuelType, int? seats,
        int? enginePowerHp, string? description
    )
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(brand))
        {
            errors.Add("brand must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(model))
        {
            errors.Add("model must not be empty.");
        }

        if (year <= 1970 || year > DateTimeOffset.UtcNow.Year)
        {
            errors.Add("year must be between 1970 and nowadays");
        }

        if (seats is < 0)
        {
            errors.Add("seats must be greater than 0.");
        }

        if (enginePowerHp is < 0)
        {
            errors.Add("enginePowerHp must be greater than 0.");
        }

        if (errors.Count > 0)
        {
            return Result<SpecificationCarEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        var specificationCar = new SpecificationCarEntity(
            Guid.NewGuid(),
            brand,
            model,
            year,
            color,
            fuelType,
            seats,
            enginePowerHp,
            description,
            DateTimeOffset.UtcNow
        );

        return Result<SpecificationCarEntity>.Success(specificationCar);
    }

    public Result UpdateDetails(string brand, string model, int year, string? color,
        SpecificationCarFuelType fuelType, int? seats, int? enginePowerHp, string? description)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(brand))
        {
            errors.Add("brand must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(model))
        {
            errors.Add("model must not be empty.");
        }

        if (year <= 1970 || year > DateTimeOffset.UtcNow.Year)
        {
            errors.Add("year must be between 1970 and nowadays");
        }

        if (seats is < 0)
        {
            errors.Add("seats must be greater than 0.");
        }

        if (enginePowerHp is < 0)
        {
            errors.Add("enginePowerHp must be greater than 0.");
        }

        if (errors.Count > 0)
        {
            return Result<SpecificationCarEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        Brand = brand;
        Model =  model;
        Year = year;
        Color = color;
        FuelType = fuelType;
        Seats =  seats;
        EnginePowerHp = enginePowerHp;
        Description = description;
        
        return Result.Success();
    }
}
