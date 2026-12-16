namespace TelematicsService.Application.Contracts.Requests;

public record HeartbeatRequest(
    DateTimeOffset? DeviceTimestampUtc,
    string? FirmwareVersion,
    long? UptimeSeconds,
    long? FreeHeapBytes,
    int? GsmSignalLevel);
