namespace TelematicsService.Application.Contracts.Requests;

public record RegisterDeviceRequest(
    string DeviceKey,
    string? Name,
    string Protocol,
    Guid? CarId);
