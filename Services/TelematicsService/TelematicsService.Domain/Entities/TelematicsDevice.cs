using Shared.Abstraction;
using Shared.Results;
using TelematicsService.Domain.Enums;

namespace TelematicsService.Domain.Entities;

public class TelematicsDevice : IEntity
{
    private TelematicsDevice()
    {
        DeviceKeyHash = string.Empty;
    }

    private TelematicsDevice(Guid id, string deviceKeyHash, string? name, TelematicsDeviceProtocol protocol, Guid? carId)
    {
        Id = id;
        DeviceKeyHash = deviceKeyHash;
        Name = name;
        Protocol = protocol;
        CarId = carId;
        Status = TelematicsDeviceStatus.Active;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public string DeviceKeyHash { get; private set; }
    public Guid? CarId { get; private set; }
    public string? Name { get; private set; }
    public TelematicsDeviceProtocol Protocol { get; private set; }
    public TelematicsDeviceStatus Status { get; private set; }
    public DateTimeOffset? LastSeenAtUtc { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? UpdatedAtUtc { get; private set; }
    DateTimeOffset IEntity.CreatedAt => CreatedAtUtc;

    public static Result<TelematicsDevice> Create(
        string deviceKeyHash,
        string? name,
        TelematicsDeviceProtocol protocol,
        Guid? carId)
    {
        if (string.IsNullOrWhiteSpace(deviceKeyHash))
        {
            return Result.Failure<TelematicsDevice>(
                Error.Validation("TelematicsDevice.InvalidDeviceKey", "deviceKey must not be empty"));
        }

        if (carId == Guid.Empty)
        {
            carId = null;
        }

        return new TelematicsDevice(Guid.NewGuid(), deviceKeyHash, name, protocol, carId);
    }

    public Result AssignCar(Guid carId)
    {
        if (carId == Guid.Empty)
        {
            return Result.Failure(Error.Validation("TelematicsDevice.InvalidCarId", "carId must not be empty"));
        }

        CarId = carId;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
        return Result.Success();
    }

    public Result EnsureCanAcceptTelemetry()
    {
        return Status == TelematicsDeviceStatus.Active
            ? Result.Success()
            : Result.Failure(Error.Failure("TelematicsDevice.Disabled", "device is not active"));
    }

    public void MarkSeen(DateTimeOffset seenAtUtc)
    {
        LastSeenAtUtc = seenAtUtc;
        UpdatedAtUtc = seenAtUtc;
    }
}
