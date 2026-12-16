using System.Text.Json;

namespace TelematicsService.Application.Contracts.Responses;

public record PendingDeviceCommandResponse(
    Guid Id,
    string Type,
    JsonElement Payload);
