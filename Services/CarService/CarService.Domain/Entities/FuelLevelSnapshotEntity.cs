using Shared.Enums;
using Shared.Results;

namespace CarService.Domain.Entities;

public class FuelLevelSnapshotEntity
{
    private FuelLevelSnapshotEntity(Guid id, Guid carId, FuelLevelUnitEnum unit, decimal fuelLevel,
        SnapshotSourceEnum source, DateTimeOffset recordedAt, DateTimeOffset receivedAt)
    {
        Id = id;
        CarId = carId;
        Unit = unit;
        FuelLevel = fuelLevel;
        Source = source;
        RecordedAt = recordedAt;
        ReceivedAt = receivedAt;
    }

    public Guid Id { get; private set; }
    public Guid CarId { get; private set; }
    public FuelLevelUnitEnum Unit { get; private set; }
    public decimal FuelLevel { get; private set; }
    public SnapshotSourceEnum Source { get; private set; }
    public DateTimeOffset RecordedAt { get; private set; }
    public DateTimeOffset ReceivedAt { get; private set; }

    public static Result<FuelLevelSnapshotEntity> Create(Guid carId, FuelLevelUnitEnum unit, decimal fuelLevel,
        SnapshotSourceEnum source, DateTimeOffset recordedAt, DateTimeOffset receivedAt)
    {
        var errors = new List<string>();

        if (carId == Guid.Empty)
        {
            errors.Add("carId must not be empty");
        }

        if (fuelLevel <= 0)
        {
            errors.Add("fuelLevel must be greater than or equal to zero");
        }

        if (unit == FuelLevelUnitEnum.Percent && fuelLevel > 100)
        {
            errors.Add("fuelLevel must be less than or equal to 100");
        }
        
        if (recordedAt > receivedAt)
        {
            errors.Add("recordedAt must be receivedAt before ");
        }

        if (errors.Count > 0)
        {
            return Result<FuelLevelSnapshotEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        var carAvailability = new FuelLevelSnapshotEntity(
            Guid.NewGuid(),
            carId,
            unit,
            fuelLevel,
            source,
            recordedAt,
            DateTimeOffset.Now);

        return Result<FuelLevelSnapshotEntity>.Success(carAvailability);
    }

    public Result UpdateSnapshot(FuelLevelUnitEnum unit, decimal fuelLevel, SnapshotSourceEnum source, DateTimeOffset recordedAt)
    {
        var errors = new List<string>();

        if (fuelLevel <= 0)
        {
            errors.Add("fuelLevel must be greater than or equal to zero");
        }

        if (unit == FuelLevelUnitEnum.Percent && fuelLevel > 100)
        {
            errors.Add("fuelLevel must be less than or equal to 100");
        }
        
        if (recordedAt > DateTimeOffset.Now)
        {
            errors.Add("recordedAt must be after recordedAt");
        }

        if (errors.Count > 0)
        {
            return Result<CarLocationSnapshotEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        Unit = unit;
        FuelLevel = fuelLevel;
        Source = source;
        RecordedAt = recordedAt;
        ReceivedAt = DateTimeOffset.Now;

        return Result.Success();
    }
}