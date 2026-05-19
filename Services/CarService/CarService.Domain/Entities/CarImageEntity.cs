using Shared.Abstraction;
using Shared.Enums;
using Shared.Results;

namespace CarService.Domain.Entities;

public class CarImageEntity : IEntity
{
    private CarImageEntity(Guid id, Guid carId, Guid fileId, CarImageTypeEnum type, int sortOrder, DateTimeOffset createdAt)
    {
        Id = id;
        CarId = carId;
        FileId = fileId;
        Type = type;
        SortOrder = sortOrder;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public Guid CarId { get; private set; }
    public Guid FileId { get; private set; }
    public CarImageTypeEnum Type { get; private set; }
    public int SortOrder { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Result<CarImageEntity> Create(Guid carId, Guid fileId,  CarImageTypeEnum type,  int sortOrder)
    {
        var errors = new List<string>();

        if (carId == Guid.Empty)
        {
            errors.Add("CarId is required.");
        }

        if (fileId == Guid.Empty)
        {
            errors.Add("FileId is required.");
        }

        if (sortOrder < 0)
        {
            errors.Add("sortOrder must be greater than 0.");
        }

        if (errors.Count > 0)
        {
            return Result<CarImageEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        var carImage = new CarImageEntity(
            Guid.NewGuid(),
            carId,
            fileId,
            type,
            sortOrder,
            DateTimeOffset.UtcNow);

        return Result<CarImageEntity>.Success(carImage);
    }
    
    public Result UpdateDisplayInfo(CarImageTypeEnum type, int sortOrder)
    {
        if (sortOrder < 0)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "sortOrder must be greater than 0."));
        }
        
        Type = type;
        SortOrder = sortOrder;

        return Result.Success();
    }
    
    public Result AttachFile(Guid fileId)
    {
        if (fileId == Guid.Empty)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "FileId is required."));
        }
        
        FileId = fileId;

        return Result.Success();
    }
}