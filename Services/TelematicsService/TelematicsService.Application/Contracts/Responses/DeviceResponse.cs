namespace TelematicsService.Application.Contracts.Responses;

public record DeviceResponse(
    Guid Id,
    Guid? CarId,
    string? Name,
    string Protocol,
    string Status,
    DateTimeOffset? LastSeenAtUtc);
