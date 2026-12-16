namespace TelematicsService.Application.Contracts.Responses;

public record TelemetryPacketResponse(
    Guid Id,
    Guid DeviceId,
    Guid? CarId,
    DateTimeOffset? DeviceTimestampUtc,
    DateTimeOffset ReceivedAtUtc,
    double? Latitude,
    double? Longitude,
    decimal? GpsSpeedKmh,
    bool GpsFix,
    int? Satellites,
    int? GsmSignalLevel,
    decimal? BatteryVoltage = null,
    decimal? FuelLevelPercent = null,
    decimal? OdometerKm = null,
    decimal? CanSpeedKmh = null,
    bool? IgnitionOn = null);
