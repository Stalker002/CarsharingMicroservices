using Shared.Abstraction;
using Shared.Enums;
using Shared.Results;

namespace CarService.Domain.Entities;

public class CarDamageReportEntity : IEntity
{
    private CarDamageReportEntity(Guid id, Guid carId, Guid? tripId, Guid? reportedByClientId, string description,
        CarDamageReportSeverityEnum severity, CarDamageReportStatusEnum status, DateTimeOffset createdAt)
    {
        Id = id;
        CarId = carId;
        TripId = tripId;
        ReportedByClientId = reportedByClientId;
        Description = description;
        Severity = severity;
        Status = status;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public Guid CarId { get; private set; }
    public Guid? TripId { get; private set; }
    public Guid? ReportedByClientId { get; private set; }
    public string Description { get; private set; }
    public CarDamageReportSeverityEnum Severity { get; private set; }
    public CarDamageReportStatusEnum Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Result<CarDamageReportEntity> Create(
        Guid carId, Guid? tripId, Guid? reportedByClientId, string description,
        CarDamageReportSeverityEnum severity, CarDamageReportStatusEnum status
    )
    {
        var errors = new List<string>();

        if (carId == Guid.Empty)
        {
            errors.Add("carId must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            errors.Add("description must not be empty.");
        }

        if (errors.Count > 0)
        {
            return Result<CarDamageReportEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        var car = new CarDamageReportEntity(
            Guid.NewGuid(),
            carId,
            tripId,
            reportedByClientId,
            description,
            severity,
            status,
            DateTimeOffset.UtcNow);

        return Result<CarDamageReportEntity>.Success(car);
    }

    public Result UpdateReportDetails(Guid tripId, Guid reportedByClientId, string description,
        CarDamageReportSeverityEnum severity)
    {
        var errors = new List<string>();

        if (tripId == Guid.Empty)
        {
            errors.Add("tripId must not be empty.");
        }
        
        if (reportedByClientId == Guid.Empty)
        {
            errors.Add("ClientId must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            errors.Add("description must not be empty.");
        }

        if (errors.Count > 0)
        {
            return Result<CarDamageReportEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        TripId = tripId;
        ReportedByClientId = reportedByClientId;
        Description = description;
        Severity = severity;

        return Result.Success();
    }

    public Result UpdateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "description must not be empty"));
        }

        Description = description;

        return Result.Success();
    }

    public void ChangeStatus(CarDamageReportStatusEnum status)
    {
        if (Status == status)
        {
            return;
        }

        Status = status;
    }
}