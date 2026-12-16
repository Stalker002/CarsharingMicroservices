namespace Shared.Contracts.Telematics;

public record TelemetryReceivedEvent(
    Guid EventId,
    DateTimeOffset OccurredAtUtc,
    Guid DeviceId,
    Guid? CarId,
    double? Latitude,
    double? Longitude,
    decimal? SpeedKmh,
    bool GpsFix);
