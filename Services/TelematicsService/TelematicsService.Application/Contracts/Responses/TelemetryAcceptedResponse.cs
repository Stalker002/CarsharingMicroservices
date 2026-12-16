namespace TelematicsService.Application.Contracts.Responses;

public record TelemetryAcceptedResponse(
    bool Accepted,
    Guid PacketId,
    DateTimeOffset ReceivedAtUtc);
