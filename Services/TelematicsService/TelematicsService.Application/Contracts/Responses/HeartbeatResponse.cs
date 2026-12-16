namespace TelematicsService.Application.Contracts.Responses;

public record HeartbeatResponse(bool Ok, DateTimeOffset ServerTimeUtc);
