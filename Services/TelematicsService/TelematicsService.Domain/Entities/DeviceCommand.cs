using Shared.Abstraction;
using Shared.Results;
using TelematicsService.Domain.Enums;

namespace TelematicsService.Domain.Entities;

public class DeviceCommand : IEntity
{
    private DeviceCommand()
    {
        PayloadJson = "{}";
    }

    private DeviceCommand(
        Guid id,
        Guid deviceId,
        DeviceCommandType type,
        string payloadJson,
        DateTimeOffset createdAtUtc,
        DateTimeOffset? expiresAtUtc)
    {
        Id = id;
        DeviceId = deviceId;
        Type = type;
        PayloadJson = payloadJson;
        Status = DeviceCommandStatus.Pending;
        CreatedAtUtc = createdAtUtc;
        ExpiresAtUtc = expiresAtUtc;
    }

    public Guid Id { get; private set; }
    public Guid DeviceId { get; private set; }
    public DeviceCommandType Type { get; private set; }
    public string PayloadJson { get; private set; }
    public DeviceCommandStatus Status { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? DeliveredAtUtc { get; private set; }
    public DateTimeOffset? AcknowledgedAtUtc { get; private set; }
    public DateTimeOffset? ExpiresAtUtc { get; private set; }
    public string? AckMessage { get; private set; }
    DateTimeOffset IEntity.CreatedAt => CreatedAtUtc;

    public static Result<DeviceCommand> Create(
        Guid deviceId,
        DeviceCommandType type,
        string payloadJson,
        DateTimeOffset createdAtUtc,
        DateTimeOffset? expiresAtUtc)
    {
        if (deviceId == Guid.Empty)
        {
            return Result.Failure<DeviceCommand>(
                Error.Validation("DeviceCommand.InvalidDeviceId", "deviceId must not be empty"));
        }

        if (expiresAtUtc <= createdAtUtc)
        {
            return Result.Failure<DeviceCommand>(
                Error.Validation("DeviceCommand.InvalidExpiration", "expiresAtUtc must be after createdAtUtc"));
        }

        return new DeviceCommand(Guid.NewGuid(), deviceId, type, payloadJson, createdAtUtc, expiresAtUtc);
    }

    public bool IsExpired(DateTimeOffset nowUtc)
    {
        return ExpiresAtUtc is not null && ExpiresAtUtc <= nowUtc;
    }

    public void MarkDelivered(DateTimeOffset deliveredAtUtc)
    {
        if (Status == DeviceCommandStatus.Pending)
        {
            Status = DeviceCommandStatus.Delivered;
            DeliveredAtUtc = deliveredAtUtc;
        }
    }

    public void MarkExpired()
    {
        Status = DeviceCommandStatus.Expired;
    }

    public Result Acknowledge(bool success, string? message, DateTimeOffset acknowledgedAtUtc)
    {
        if (Status is not (DeviceCommandStatus.Delivered or DeviceCommandStatus.Pending))
        {
            return Result.Failure(Error.Conflict("DeviceCommand.InvalidStatus", "command cannot be acknowledged"));
        }

        Status = success ? DeviceCommandStatus.Acknowledged : DeviceCommandStatus.Failed;
        AcknowledgedAtUtc = acknowledgedAtUtc;
        AckMessage = message;
        return Result.Success();
    }
}
