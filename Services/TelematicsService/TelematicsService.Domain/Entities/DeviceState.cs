using Shared.Abstraction;

namespace TelematicsService.Domain.Entities;

public class DeviceState : IEntity
{
    private DeviceState()
    {
    }

    private DeviceState(Guid deviceId, Guid? carId, DateTimeOffset updatedAtUtc)
    {
        DeviceId = deviceId;
        Id = deviceId;
        CarId = carId;
        UpdatedAtUtc = updatedAtUtc;
    }

    public Guid Id { get; private set; }
    public Guid DeviceId { get; private set; }
    public Guid? CarId { get; private set; }
    public Guid? LastTelemetryPacketId { get; private set; }
    public double? LastLatitude { get; private set; }
    public double? LastLongitude { get; private set; }
    public decimal? LastSpeedKmh { get; private set; }
    public bool GpsFix { get; private set; }
    public DateTimeOffset? LastSeenAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    DateTimeOffset IEntity.CreatedAt => UpdatedAtUtc;

    public static DeviceState Create(Guid deviceId, Guid? carId, DateTimeOffset nowUtc)
    {
        return new DeviceState(deviceId, carId, nowUtc);
    }

    public void ApplyTelemetry(TelemetryPacket packet)
    {
        CarId = packet.CarId;
        LastTelemetryPacketId = packet.Id;
        LastLatitude = packet.Latitude;
        LastLongitude = packet.Longitude;
        LastSpeedKmh = packet.GpsSpeedKmh ?? packet.CanSpeedKmh;
        GpsFix = packet.GpsFix;
        LastSeenAtUtc = packet.ReceivedAtUtc;
        UpdatedAtUtc = packet.ReceivedAtUtc;
    }

    public void ApplyHeartbeat(Guid? carId, DateTimeOffset receivedAtUtc)
    {
        CarId = carId;
        LastSeenAtUtc = receivedAtUtc;
        UpdatedAtUtc = receivedAtUtc;
    }
}
