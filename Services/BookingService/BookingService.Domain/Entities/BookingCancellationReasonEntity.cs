using Shared.Results;

namespace BookingService.Domain.Entities;

public class BookingCancellationReasonEntity
{
    private BookingCancellationReasonEntity(Guid id, string code, string name, bool isClientVisible,
        DateTimeOffset createdAt)
    {
        Id = id;
        Code = code;
        Name = name;
        IsClientVisible = isClientVisible;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public bool IsClientVisible { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Result<BookingCancellationReasonEntity> Create(
        string code, string name, bool isClientVisible)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(code))
        {
            errors.Add("code must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add("name must not be empty.");
        }

        if (errors.Count > 0)
        {
            return Result<BookingCancellationReasonEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        var booking = new BookingCancellationReasonEntity(
            Guid.NewGuid(),
            code.Trim(),
            name.Trim(),
            isClientVisible,
            DateTimeOffset.UtcNow);

        return Result.Success(booking);
    }

    public Result SetClientVisibility(bool isClientVisible)
    {
        IsClientVisible = isClientVisible;
        
        return Result.Success();
    }

    public Result Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<BookingCancellationReasonEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "Name must not be empty."));
        }

        Name = name.Trim();
        
        return Result.Success();
    }
    
    public Result UpdateCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Result<BookingCancellationReasonEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "Code must not be empty."));
        }

        Code = code.Trim();
        
        return Result.Success();
    }
}