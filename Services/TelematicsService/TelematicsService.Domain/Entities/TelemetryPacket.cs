using System.Text.Json;
using Shared.Abstraction;
using Shared.Results;

namespace TelematicsService.Domain.Entities;

public class TelemetryPacket : IEntity
{
    private TelemetryPacket()
    {
        RawPayloadJson = "{}";
    }

    private TelemetryPacket(
        Guid id,
        Guid deviceId,
        Guid? carId,
        DateTimeOffset? deviceTimestampUtc,
        DateTimeOffset receivedAtUtc,
        double? latitude,
        double? longitude,
        decimal? gpsSpeedKmh,
        decimal? headingDegrees,
        decimal? altitudeMeters,
        int? satellites,
        decimal? hdop,
        bool gpsFix,
        decimal? batteryVoltage,
        decimal? fuelLevelPercent,
        decimal? odometerKm,
        int? gsmSignalLevel,
        decimal? canSpeedKmh,
        bool? ignitionOn,
        string rawPayloadJson)
    {
        Id = id;
        DeviceId = deviceId;
        CarId = carId;
        DeviceTimestampUtc = deviceTimestampUtc;
        ReceivedAtUtc = receivedAtUtc;
        Latitude = latitude;
        Longitude = longitude;
        GpsSpeedKmh = gpsSpeedKmh;
        HeadingDegrees = headingDegrees;
        AltitudeMeters = altitudeMeters;
        Satellites = satellites;
        Hdop = hdop;
        GpsFix = gpsFix;
        BatteryVoltage = batteryVoltage;
        FuelLevelPercent = fuelLevelPercent;
        OdometerKm = odometerKm;
        GsmSignalLevel = gsmSignalLevel;
        CanSpeedKmh = canSpeedKmh;
        IgnitionOn = ignitionOn;
        RawPayloadJson = rawPayloadJson;
    }

    public Guid Id { get; private set; }
    public Guid DeviceId { get; private set; }
    public Guid? CarId { get; private set; }
    public DateTimeOffset? DeviceTimestampUtc { get; private set; }
    public DateTimeOffset ReceivedAtUtc { get; private set; }
    public double? Latitude { get; private set; }
    public double? Longitude { get; private set; }
    public decimal? GpsSpeedKmh { get; private set; }
    public decimal? HeadingDegrees { get; private set; }
    public decimal? AltitudeMeters { get; private set; }
    public int? Satellites { get; private set; }
    public decimal? Hdop { get; private set; }
    public bool GpsFix { get; private set; }
    public decimal? BatteryVoltage { get; private set; }
    public decimal? FuelLevelPercent { get; private set; }
    public decimal? OdometerKm { get; private set; }
    public int? GsmSignalLevel { get; private set; }
    public decimal? CanSpeedKmh { get; private set; }
    public bool? IgnitionOn { get; private set; }
    public string RawPayloadJson { get; private set; }
    DateTimeOffset IEntity.CreatedAt => ReceivedAtUtc;

    public static Result<TelemetryPacket> Create(
        Guid deviceId,
        Guid? carId,
        DateTimeOffset? deviceTimestampUtc,
        DateTimeOffset receivedAtUtc,
        double? latitude,
        double? longitude,
        decimal? gpsSpeedKmh,
        decimal? headingDegrees,
        decimal? altitudeMeters,
        int? satellites,
        decimal? hdop,
        bool gpsFix,
        decimal? batteryVoltage,
        decimal? fuelLevelPercent,
        decimal? odometerKm,
        int? gsmSignalLevel,
        decimal? canSpeedKmh,
        bool? ignitionOn,
        object rawPayload)
    {
        var errors = new List<string>();

        if (deviceId == Guid.Empty)
        {
            errors.Add("deviceId must not be empty");
        }

        if (latitude is < -90 or > 90)
        {
            errors.Add("latitude must be between -90 and 90");
        }

        if (longitude is < -180 or > 180)
        {
            errors.Add("longitude must be between -180 and 180");
        }

        if (gpsSpeedKmh < 0)
        {
            errors.Add("gpsSpeedKmh must be greater than or equal to zero");
        }

        if (satellites < 0)
        {
            errors.Add("satellites must be greater than or equal to zero");
        }

        if (hdop < 0)
        {
            errors.Add("hdop must be greater than or equal to zero");
        }

        if (batteryVoltage < 0)
        {
            errors.Add("batteryVoltage must be greater than or equal to zero");
        }

        if (deviceTimestampUtc > receivedAtUtc.AddMinutes(5))
        {
            errors.Add("deviceTimestampUtc must not be more than five minutes in the future");
        }

        if (gpsFix && (latitude is null || longitude is null))
        {
            errors.Add("latitude and longitude are required when gpsFix is true");
        }

        if (errors.Count > 0)
        {
            return Result.Failure<TelemetryPacket>(
                Error.Validation("TelemetryPacket.Invalid", string.Join("; ", errors)));
        }

        var rawJson = JsonSerializer.Serialize(rawPayload);
        return new TelemetryPacket(
            Guid.NewGuid(),
            deviceId,
            carId,
            deviceTimestampUtc,
            receivedAtUtc,
            latitude,
            longitude,
            gpsSpeedKmh,
            headingDegrees,
            altitudeMeters,
            satellites,
            hdop,
            gpsFix,
            batteryVoltage,
            fuelLevelPercent,
            odometerKm,
            gsmSignalLevel,
            canSpeedKmh,
            ignitionOn,
            rawJson);
    }
}
