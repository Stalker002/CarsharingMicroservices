using Shared.Enums;
using Shared.Results;

namespace BookingService.Domain.Entities;

public class ReservationLockEntity
{
    private ReservationLockEntity(Guid id, Guid carId, Guid clientId, Guid? bookingId, ReservationLockStatusEnum status,
        string idempotencyKey, DateTimeOffset lockedAt, DateTimeOffset expiresAt, DateTimeOffset? releasedAt,
        string? releaseReason)
    {
        Id = id;
        CarId = carId;
        ClientId = clientId;
        BookingId = bookingId;
        Status = status;
        IdempotencyKey = idempotencyKey;
        LockedAt = lockedAt;
        ExpiresAt = expiresAt;
        ReleasedAt = releasedAt;
        ReleaseReason = releaseReason;
    }

    public Guid Id { get; private set; }
    public Guid CarId { get; private set; }
    public Guid ClientId { get; private set; }
    public Guid? BookingId { get; private set; }
    public ReservationLockStatusEnum Status { get; private set; }
    public string IdempotencyKey { get; private set; }
    public DateTimeOffset LockedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? ReleasedAt { get; private set; }
    public string? ReleaseReason { get; private set; }

    public static Result<ReservationLockEntity> Create(
        Guid carId, Guid clientId, ReservationLockStatusEnum status, string idempotencyKey, DateTimeOffset lockedAt,
        DateTimeOffset expiresAt)
    {
        var errors = new List<string>();

        if (carId == Guid.Empty)
        {
            errors.Add("carId must not be empty.");
        }

        if (clientId == Guid.Empty)
        {
            errors.Add("clientId must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            errors.Add("idempotencyKey must not be empty.");
        }

        if (lockedAt > expiresAt)
        {
            errors.Add("lockedAt must be less than expiresAt");
        }

        if (errors.Count > 0)
        {
            return Result<ReservationLockEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        var booking = new ReservationLockEntity(
            Guid.NewGuid(),
            carId,
            clientId,
            null,
            ReservationLockStatusEnum.Active,
            idempotencyKey,
            lockedAt,
            expiresAt,
            null,
            null);

        return Result.Success(booking);
    }

    public Result Confirm()
    {
        Status =  ReservationLockStatusEnum.Confirmed;

        return Result.Success();
    }

    public Result AttachBooking(Guid bookingId)
    {
        if (bookingId == Guid.Empty)
        {
            return Result<BookingCancellationReasonEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "bookingId must not be empty."));
        }

        BookingId = bookingId;

        return Result.Success();
    }

    public Result Release(string reason, DateTimeOffset releasedAt)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            return Result<BookingCancellationReasonEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "Reason must not be empty."));
        }
        
        if (releasedAt > LockedAt)
        {
            return Result<BookingCancellationReasonEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "releasedAt must be less than lockedAt"));
        }

        Status =  ReservationLockStatusEnum.Released;
        ReleasedAt = releasedAt;
        ReleaseReason = reason;

        return Result.Success();
    }
    
    public Result Expire(DateTimeOffset expiresAt)
    {
        if (expiresAt > LockedAt)
        {
            return Result<BookingCancellationReasonEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "expiresAt must be less than lockedAt"));
        }

        ExpiresAt = expiresAt;
        if (expiresAt > DateTime.UtcNow)
        {
            Status =  ReservationLockStatusEnum.Expired;
        }
        
        return Result.Success();
    }
    
    public Result Cancel()
    {
        Status =  ReservationLockStatusEnum.Cancelled;
        
        return Result.Success();
    }
}