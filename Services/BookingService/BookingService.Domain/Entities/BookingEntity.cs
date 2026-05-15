using Shared.Enums;
using Shared.Results;

namespace BookingService.Domain.Entities;

public class BookingEntity
{
    private BookingEntity(Guid id, Guid clientId, Guid carId, BookingStatusEnum status, DateTimeOffset startTime,
        DateTimeOffset? endTime, DateTimeOffset expiresTime, Guid? cancellationReasonId, DateTimeOffset createdAt,
        DateTimeOffset? updatedAt)
    {
        Id = id;
        ClientId = clientId;
        CarId = carId;
        Status = status;
        StartTime = startTime;
        EndTime = endTime;
        ExpiresTime = expiresTime;
        CancellationReasonId = cancellationReasonId;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; private set; }
    public Guid ClientId { get; private set; }
    public BookingStatusEnum Status { get; private set; }
    public Guid CarId { get; private set; }
    public DateTimeOffset StartTime { get; private set; }
    public DateTimeOffset? EndTime { get; private set; }
    public DateTimeOffset ExpiresTime { get; }
    public Guid? CancellationReasonId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public static Result<BookingEntity> Create(
        Guid clientId,
        Guid carId,
        DateTimeOffset startTime,
        Guid? cancellationReasonId = null,
        TimeSpan? reservationDuration = null)
    {
        var errors = new List<string>();

        if (clientId == Guid.Empty)
        {
            errors.Add("clientId must not be empty.");
        }

        if (carId == Guid.Empty)
        {
            errors.Add("carId must not be empty.");
        }

        if (startTime >= DateTimeOffset.UtcNow)
        {
            errors.Add("startTime must be less than or equal to current date.");
        }

        if (cancellationReasonId == Guid.Empty)
        {
            errors.Add("cancellationReasonId must not be empty when specified.");
        }

        if (reservationDuration.HasValue && reservationDuration.Value <= TimeSpan.Zero)
        {
            errors.Add("reservationDuration must be positive.");
        }

        if (errors.Count > 0)
        {
            return Result<BookingEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        var duration = reservationDuration ?? TimeSpan.FromMinutes(20);
        var booking = new BookingEntity(
            Guid.NewGuid(),
            clientId,
            carId,
            BookingStatusEnum.Active,
            startTime,
            null,
            DateTimeOffset.UtcNow.Add(duration),
            cancellationReasonId,
            DateTimeOffset.UtcNow,
            null);

        return Result<BookingEntity>.Success(booking);
    }

    public Result UpdateClientId(Guid clientId)
    {
        if (clientId == Guid.Empty)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "clientId must not be empty"));
        }
        
        ClientId = clientId;
        UpdatedAt = DateTimeOffset.UtcNow;
        
        return Result.Success();
    }
    
    public Result UpdateCarId(Guid carId)
    {
        if (carId == Guid.Empty)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "carId must not be empty"));
        }
        
        CarId = carId;
        UpdatedAt = DateTimeOffset.UtcNow;
        
        return Result.Success();
    }
    
    public void ChangeStatus(BookingStatusEnum status)
    {
        if (Status == status)
        {
            return;
        }
        
        Status = status;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public Result UpdateCancellationReasonId(Guid cancellationReasonId)
    {
        if (cancellationReasonId == Guid.Empty)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "cancellationReasonId must not be empty"));
        }

        if (Status is not (BookingStatusEnum.Active or BookingStatusEnum.Confirmed))
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "cancellationReasonId must be active or confirmed"));
        }

        Status = BookingStatusEnum.Cancelled;
        CancellationReasonId = cancellationReasonId;
        EndTime = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
        
        return Result.Success();
    }

    public Result ChangeExpiration(DateTimeOffset expiresTime)
    {
        if (expiresTime == DateTimeOffset.MinValue || expiresTime > DateTimeOffset.UtcNow)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "expiresTime must be less than or equal to current date"));
        }

        Status = BookingStatusEnum.Expired;
        EndTime = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
        
        return Result.Success();
    }

    public Result Finish()
    {
        if (Status != BookingStatusEnum.Confirmed)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "Only a confirmed booking can be completed."));
        }

        Status = BookingStatusEnum.Completed;
        EndTime = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
        
        return Result.Success();
    }
}