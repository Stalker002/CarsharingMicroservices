using System.Text.Json;

namespace TelematicsService.Application.Contracts.Requests;

public record CreateDeviceCommandRequest(
    string Type,
    JsonElement Payload,
    DateTimeOffset? ExpiresAtUtc);
