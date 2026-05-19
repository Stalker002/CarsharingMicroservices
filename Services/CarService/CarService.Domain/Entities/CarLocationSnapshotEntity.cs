using System.Drawing;
using Shared.Abstraction;
using Shared.Enums;
using Shared.Results;

namespace CarService.Domain.Entities;

public class CarLocationSnapshotEntity : IEntity
{
    private CarLocationSnapshotEntity(Guid id, Guid carId, Point location, decimal? speedKmh,
        SnapshotSourceEnum source, DateTimeOffset recordedAt, DateTimeOffset receivedAt, DateTimeOffset createdAt)
    {
        Id = id;
        CarId = carId;
        Location = location;
        SpeedKmh = speedKmh;
        Source = source;
        RecordedAt = recordedAt;
        ReceivedAt = receivedAt;
        CreatedAt =  createdAt;
    }

    public Guid Id { get; private set; }
    public Guid CarId { get; private set; }
    public Point Location { get; private set; }
    public decimal? SpeedKmh { get; private set; }
    public SnapshotSourceEnum Source { get; private set; }
    public DateTimeOffset RecordedAt { get; private set; }
    public DateTimeOffset ReceivedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Result<CarLocationSnapshotEntity> Create(Guid carId, Point location, decimal? speedKmh,
        SnapshotSourceEnum source, DateTimeOffset recordedAt, DateTimeOffset receivedAt)
    {
        var errors = new List<string>();

        if (carId == Guid.Empty)
        {
            errors.Add("carId must not be empty");
        }

        if (location == Point.Empty)
        {
            errors.Add("location must not be empty");
        }

        if (speedKmh <= 0)
        {
            errors.Add("speedKmh must be greater than or equal to zero");
        }
        
        if (recordedAt > receivedAt)
        {
            errors.Add("recordedAt must be receivedAt before ");
        }

        if (errors.Count > 0)
        {
            return Result<CarLocationSnapshotEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        var carAvailability = new CarLocationSnapshotEntity(
            Guid.NewGuid(),
            carId,
            location,
            speedKmh,
            source,
            recordedAt,
            DateTimeOffset.Now,
            DateTimeOffset.Now);

        return Result<CarLocationSnapshotEntity>.Success(carAvailability);
    }

    public Result UpdateSnapshot(Point location, decimal speedKmh, SnapshotSourceEnum source, DateTimeOffset recordedAt)
    {
        var errors = new List<string>();

        if (location == Point.Empty)
        {
            errors.Add("location must not be empty");
        }

        if (speedKmh <= 0)
        {
            errors.Add("speedKmh must be greater than or equal to zero");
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

        Location = location;
        SpeedKmh = speedKmh;
        Source = source;
        RecordedAt = recordedAt;
        ReceivedAt = DateTimeOffset.Now;

        return Result.Success();
    }
}