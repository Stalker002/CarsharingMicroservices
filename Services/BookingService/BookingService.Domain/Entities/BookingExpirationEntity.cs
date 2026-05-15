using Shared.Enums;
using Shared.Results;

namespace BookingService.Domain.Entities;

public class BookingExpirationEntity
{
    private BookingExpirationEntity(Guid id, Guid carId, Guid clientId, Guid? bookingId,
        BookingExpirationStatusEnum status, DateTimeOffset? processed, int attemptCount, string? lastError,
        DateTimeOffset createdAt)
    {
        Id = id;
        CarId = carId;
        ClientId = clientId;
        BookingId = bookingId;
        Status = status;
        ProcessedAt = processed;
        AttemptCount = attemptCount;
        LastError = lastError;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public Guid CarId { get; private set; }
    public Guid ClientId { get; private set; }
    public Guid? BookingId { get; private set; }
    public BookingExpirationStatusEnum Status { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? ProcessedAt { get; private set; }
    public int AttemptCount { get; private set; }
    public string? LastError { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Result<BookingExpirationEntity> Create(
        Guid carId, Guid clientId, Guid bookingId, BookingExpirationStatusEnum status, DateTimeOffset expiresAt,
        DateTimeOffset createdAt)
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
        
        if (bookingId == Guid.Empty)
        {
            errors.Add("bookingId must not be empty.");
        }

        if (expiresAt > createdAt)
        {
            errors.Add("lockedAt must be less than expiresAt");
        }

        if (errors.Count > 0)
        {
            return Result<BookingExpirationEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        var booking = new BookingExpirationEntity(
            Guid.NewGuid(),
            carId,
            clientId,
            bookingId,
            status,
            null,
            0,
            null,
            createdAt);

        return Result.Success(booking);
    }

    public Result StartProcessing()
    {
        Status = BookingExpirationStatusEnum.Processing;

        return Result.Success();
    }

    public Result Complete(DateTimeOffset processedAt)
    {
        if (processedAt > ExpiresAt)
        {
            return Result<BookingCancellationReasonEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "processedAt must be less than expiresAt"));
        }
        
        Status = BookingExpirationStatusEnum.Completed;
        ProcessedAt = processedAt;

        return Result.Success();
    }
    
    public Result Skip(DateTimeOffset processedAt)
    {
        if (processedAt > ExpiresAt)
        {
            return Result<BookingCancellationReasonEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "processedAt must be less than expiresAt"));
        }
        
        Status = BookingExpirationStatusEnum.Skipped;
        ProcessedAt = processedAt;

        return Result.Success();
    }

    public Result ProcessingError(string error)
    {
        if (string.IsNullOrWhiteSpace(error))
        {
            return Result<BookingExpirationStatusEnum>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "error is required"));
        }

        LastError = error;
        AttemptCount++;
        
        return Result.Success();
    }

    public Result IncrementAttempt()
    {
        AttemptCount++;
        
        return Result.Success();
    }
}