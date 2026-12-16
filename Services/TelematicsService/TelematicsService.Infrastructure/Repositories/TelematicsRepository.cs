using Microsoft.EntityFrameworkCore;
using TelematicsService.Application.Interfaces;
using TelematicsService.Domain.Entities;
using TelematicsService.Domain.Enums;

namespace TelematicsService.Infrastructure.Repositories;

public class TelematicsRepository(TelematicsDbContext dbContext) : ITelematicsRepository
{
    public Task<bool> DeviceKeyHashExistsAsync(string deviceKeyHash, CancellationToken cancellationToken)
    {
        return dbContext.TelematicsDevices.AnyAsync(x => x.DeviceKeyHash == deviceKeyHash, cancellationToken);
    }

    public async Task<IReadOnlyList<TelematicsDevice>> GetDevicesAsync(CancellationToken cancellationToken)
    {
        return await dbContext.TelematicsDevices
            .AsNoTracking()
            .OrderByDescending(x => x.LastSeenAtUtc ?? x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<TelematicsDevice?> GetDeviceByIdAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        return dbContext.TelematicsDevices.FirstOrDefaultAsync(x => x.Id == deviceId, cancellationToken);
    }

    public Task<TelematicsDevice?> GetDeviceByKeyHashAsync(string deviceKeyHash, CancellationToken cancellationToken)
    {
        return dbContext.TelematicsDevices.FirstOrDefaultAsync(x => x.DeviceKeyHash == deviceKeyHash, cancellationToken);
    }

    public Task<TelematicsDevice?> GetDeviceByCarIdAsync(Guid carId, CancellationToken cancellationToken)
    {
        return dbContext.TelematicsDevices.FirstOrDefaultAsync(x => x.CarId == carId, cancellationToken);
    }

    public async Task AddDeviceAsync(TelematicsDevice device, CancellationToken cancellationToken)
    {
        await dbContext.TelematicsDevices.AddAsync(device, cancellationToken);
    }

    public async Task AddPacketAsync(TelemetryPacket packet, CancellationToken cancellationToken)
    {
        await dbContext.TelemetryPackets.AddAsync(packet, cancellationToken);
    }

    public Task<DeviceState?> GetStateByDeviceIdAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        return dbContext.DeviceStates.FirstOrDefaultAsync(x => x.DeviceId == deviceId, cancellationToken);
    }

    public Task<DeviceState?> GetStateByCarIdAsync(Guid carId, CancellationToken cancellationToken)
    {
        return dbContext.DeviceStates.FirstOrDefaultAsync(x => x.CarId == carId, cancellationToken);
    }

    public async Task AddStateAsync(DeviceState state, CancellationToken cancellationToken)
    {
        await dbContext.DeviceStates.AddAsync(state, cancellationToken);
    }

    public async Task<(IReadOnlyList<TelemetryPacket> Items, int TotalCount)> GetPacketsAsync(
        Guid deviceId,
        Guid? carId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.TelemetryPackets.AsNoTracking().Where(x => x.DeviceId == deviceId);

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

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(x => x.ReceivedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddCommandAsync(DeviceCommand command, CancellationToken cancellationToken)
    {
        await dbContext.DeviceCommands.AddAsync(command, cancellationToken);
    }

    public Task<DeviceCommand?> GetCommandByIdAsync(Guid commandId, CancellationToken cancellationToken)
    {
        return dbContext.DeviceCommands.FirstOrDefaultAsync(x => x.Id == commandId, cancellationToken);
    }

    public async Task<IReadOnlyList<DeviceCommand>> GetPendingCommandsAsync(
        Guid deviceId,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken)
    {
        return await dbContext.DeviceCommands
            .Where(x => x.DeviceId == deviceId && x.Status == DeviceCommandStatus.Pending)
            .Where(x => x.ExpiresAtUtc == null || x.ExpiresAtUtc > nowUtc)
            .OrderBy(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
