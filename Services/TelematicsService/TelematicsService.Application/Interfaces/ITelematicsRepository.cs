using TelematicsService.Domain.Entities;

namespace TelematicsService.Application.Interfaces;

public interface ITelematicsRepository
{
    Task<bool> DeviceKeyHashExistsAsync(string deviceKeyHash, CancellationToken cancellationToken);
    Task<IReadOnlyList<TelematicsDevice>> GetDevicesAsync(CancellationToken cancellationToken);
    Task<TelematicsDevice?> GetDeviceByIdAsync(Guid deviceId, CancellationToken cancellationToken);
    Task<TelematicsDevice?> GetDeviceByKeyHashAsync(string deviceKeyHash, CancellationToken cancellationToken);
    Task<TelematicsDevice?> GetDeviceByCarIdAsync(Guid carId, CancellationToken cancellationToken);
    Task AddDeviceAsync(TelematicsDevice device, CancellationToken cancellationToken);
    Task AddPacketAsync(TelemetryPacket packet, CancellationToken cancellationToken);
    Task<DeviceState?> GetStateByDeviceIdAsync(Guid deviceId, CancellationToken cancellationToken);
    Task<DeviceState?> GetStateByCarIdAsync(Guid carId, CancellationToken cancellationToken);
    Task AddStateAsync(DeviceState state, CancellationToken cancellationToken);
    Task<(IReadOnlyList<TelemetryPacket> Items, int TotalCount)> GetPacketsAsync(
        Guid deviceId,
        Guid? carId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task AddCommandAsync(DeviceCommand command, CancellationToken cancellationToken);
    Task<DeviceCommand?> GetCommandByIdAsync(Guid commandId, CancellationToken cancellationToken);
    Task<IReadOnlyList<DeviceCommand>> GetPendingCommandsAsync(Guid deviceId, DateTimeOffset nowUtc, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
