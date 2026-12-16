using TelematicsService.Application.Interfaces;
using TelematicsService.Domain.Entities;
using TelematicsService.Domain.Enums;

namespace TelematicsService.Infrastructure.Repositories;

/// <summary>
/// Thread-safe in-memory telematics repository for standalone / Wokwi simulation runs without PostgreSQL.
/// </summary>
public sealed class InMemoryTelematicsRepository : ITelematicsRepository
{
    private const int MaxStoredPackets = 5000;
    private readonly Lock _sync = new();
    private readonly List<TelematicsDevice> _devices = [];
    private readonly List<TelemetryPacket> _packets = [];
    private readonly List<DeviceState> _states = [];
    private readonly List<DeviceCommand> _commands = [];

    public Task<bool> DeviceKeyHashExistsAsync(string deviceKeyHash, CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            return Task.FromResult(_devices.Any(x => x.DeviceKeyHash == deviceKeyHash));
        }
    }

    public Task<IReadOnlyList<TelematicsDevice>> GetDevicesAsync(CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            IReadOnlyList<TelematicsDevice> result = _devices
                .OrderByDescending(x => x.LastSeenAtUtc ?? x.CreatedAtUtc)
                .ToList();
            return Task.FromResult(result);
        }
    }

    public Task<TelematicsDevice?> GetDeviceByIdAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            return Task.FromResult(_devices.FirstOrDefault(x => x.Id == deviceId));
        }
    }

    public Task<TelematicsDevice?> GetDeviceByKeyHashAsync(string deviceKeyHash, CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            return Task.FromResult(_devices.FirstOrDefault(x => x.DeviceKeyHash == deviceKeyHash));
        }
    }

    public Task<TelematicsDevice?> GetDeviceByCarIdAsync(Guid carId, CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            return Task.FromResult(_devices.FirstOrDefault(x => x.CarId == carId));
        }
    }

    public Task AddDeviceAsync(TelematicsDevice device, CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            _devices.Add(device);
            return Task.CompletedTask;
        }
    }

    public Task AddPacketAsync(TelemetryPacket packet, CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            _packets.Add(packet);
            if (_packets.Count > MaxStoredPackets)
            {
                _packets.RemoveRange(0, _packets.Count - MaxStoredPackets);
            }

            return Task.CompletedTask;
        }
    }

    public Task<DeviceState?> GetStateByDeviceIdAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            return Task.FromResult(_states.FirstOrDefault(x => x.DeviceId == deviceId));
        }
    }

    public Task<DeviceState?> GetStateByCarIdAsync(Guid carId, CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            return Task.FromResult(_states.FirstOrDefault(x => x.CarId == carId));
        }
    }

    public Task AddStateAsync(DeviceState state, CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            _states.Add(state);
            return Task.CompletedTask;
        }
    }

    public Task<(IReadOnlyList<TelemetryPacket> Items, int TotalCount)> GetPacketsAsync(
        Guid deviceId,
        Guid? carId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            IEnumerable<TelemetryPacket> query = _packets.Where(x => x.DeviceId == deviceId);

            if (carId is not null)
            {
                query = query.Where(x => x.CarId == carId);
            }

            if (fromUtc is not null)
            {
                query = query.Where(x => x.ReceivedAtUtc >= fromUtc);
            }

            if (toUtc is not null)
            {
                query = query.Where(x => x.ReceivedAtUtc <= toUtc);
            }

            var filtered = query.OrderByDescending(x => x.ReceivedAtUtc).ToList();
            var totalCount = filtered.Count;
            IReadOnlyList<TelemetryPacket> items = filtered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult((items, totalCount));
        }
    }

    public Task AddCommandAsync(DeviceCommand command, CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            _commands.Add(command);
            return Task.CompletedTask;
        }
    }

    public Task<DeviceCommand?> GetCommandByIdAsync(Guid commandId, CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            return Task.FromResult(_commands.FirstOrDefault(x => x.Id == commandId));
        }
    }

    public Task<IReadOnlyList<DeviceCommand>> GetPendingCommandsAsync(
        Guid deviceId,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            IReadOnlyList<DeviceCommand> result = _commands
                .Where(x => x.DeviceId == deviceId && x.Status == DeviceCommandStatus.Pending)
                .Where(x => x.ExpiresAtUtc == null || x.ExpiresAtUtc > nowUtc)
                .OrderBy(x => x.CreatedAtUtc)
                .ToList();
            return Task.FromResult(result);
        }
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
