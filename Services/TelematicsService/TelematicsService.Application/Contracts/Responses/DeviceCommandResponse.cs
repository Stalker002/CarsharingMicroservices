using System.Text.Json;

namespace TelematicsService.Application.Contracts.Responses;

public record DeviceCommandResponse(
    Guid Id,
    string Type,
    JsonElement Payload,
    string Status,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? ExpiresAtUtc);
