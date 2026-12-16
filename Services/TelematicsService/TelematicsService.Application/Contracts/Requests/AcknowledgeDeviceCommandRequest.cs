namespace TelematicsService.Application.Contracts.Requests;

public record AcknowledgeDeviceCommandRequest(bool Success, string? Message);
