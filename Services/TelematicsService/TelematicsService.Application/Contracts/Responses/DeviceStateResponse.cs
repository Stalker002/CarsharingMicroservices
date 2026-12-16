namespace TelematicsService.Application.Contracts.Responses;

public record DeviceStateResponse(
    Guid DeviceId,
    Guid? CarId,
    bool IsOnline,
    DateTimeOffset? LastSeenAtUtc,
    double? LastLatitude,
    double? LastLongitude,
    decimal? LastSpeedKmh,
    bool GpsFix);
