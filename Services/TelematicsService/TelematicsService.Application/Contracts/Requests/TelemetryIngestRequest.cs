namespace TelematicsService.Application.Contracts.Requests;

public record TelemetryIngestRequest(
    DateTimeOffset? DeviceTimestampUtc,
    double? Latitude,
    double? Longitude,
    decimal? GpsSpeedKmh,
    decimal? HeadingDegrees,
    decimal? AltitudeMeters,
    int? Satellites,
    decimal? Hdop,
    bool GpsFix,
    decimal? BatteryVoltage,
    decimal? FuelLevelPercent,
    decimal? OdometerKm,
    int? GsmSignalLevel,
    decimal? CanSpeedKmh,
    bool? IgnitionOn);
