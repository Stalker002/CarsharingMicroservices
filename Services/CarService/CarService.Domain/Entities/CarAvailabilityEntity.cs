using Shared.Abstraction;
using Shared.Results;

namespace CarService.Domain.Entities;

public class CarAvailabilityEntity : IEntity
{
    private CarAvailabilityEntity(Guid id, Guid carId, bool isAvailable, string? reason, Guid? reservedByBookingId,
        Guid? currentTripId, DateTimeOffset? updatedAt, DateTimeOffset createdAt)
    {
        Id = id;
        CarId = carId;
        IsAvailable = isAvailable;
        Reason = reason;
        ReservedByBookingId = reservedByBookingId;
        CurrentTripId = currentTripId;
        UpdatedAt = updatedAt;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public Guid CarId { get; private set; }
    public bool IsAvailable { get; private set; }
    public string? Reason { get; private set; }
    public Guid? ReservedByBookingId { get; private set; }
    public Guid? CurrentTripId { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Result<CarAvailabilityEntity> Create(
        Guid carId, bool isAvailable, string? reason, Guid? reservedByBookingId, Guid? currentTripId
    )
    {
        var errors = new List<string>();

        if (carId == Guid.Empty)
        {
            errors.Add("carId must not be empty");
        }

        if (errors.Count > 0)
        {
            return Result<CarAvailabilityEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        var carAvailability = new CarAvailabilityEntity(
            Guid.NewGuid(),
            carId,
            isAvailable,
            reason,
            reservedByBookingId,
            currentTripId,
            null,
            DateTimeOffset.UtcNow);

        return Result<CarAvailabilityEntity>.Success(carAvailability);
    }

    public void MarkAvailable()
    {
        if (IsAvailable)
        {
            return;
        }

        IsAvailable = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public Result MarkUnavailable(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "reason must not be empty"));
        }

        IsAvailable = false;
        Reason = reason;
        UpdatedAt = DateTimeOffset.UtcNow;
        
        return Result.Success();
    }
    
    
    public Result ReserveForBooking(Guid reservedByBookingId)
    {
        if (reservedByBookingId == Guid.Empty)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "reservedByBookingId must not be empty"));
        }
        
        ReservedByBookingId = reservedByBookingId;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    public Result AttachCurrentTrip(Guid currentTripId)
    {
        if (currentTripId == Guid.Empty)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "currentTripId must not be empty"));
        }

        CurrentTripId = currentTripId;
        UpdatedAt = DateTimeOffset.UtcNow;
        
        return Result.Success();
    }
}