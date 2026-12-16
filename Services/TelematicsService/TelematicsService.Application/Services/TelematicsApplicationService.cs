using System.Text.Json;
using Microsoft.Extensions.Options;
using Shared.Results;
using TelematicsService.Application.Contracts.Requests;
using TelematicsService.Application.Contracts.Responses;
using TelematicsService.Application.Interfaces;
using TelematicsService.Application.Options;
using TelematicsService.Domain.Entities;
using TelematicsService.Domain.Enums;

namespace TelematicsService.Application.Services;

public class TelematicsApplicationService(
    ITelematicsRepository repository,
    IDeviceKeyHasher deviceKeyHasher,
    ITelematicsEventPublisher eventPublisher,
    IOptions<TelematicsOptions> options)
{
    public async Task<IReadOnlyList<DeviceResponse>> GetDevicesAsync(CancellationToken cancellationToken)
    {
        var devices = await repository.GetDevicesAsync(cancellationToken);
        return devices.Select(MapDevice).ToList();
    }

    public async Task EnsureDefaultTestDeviceAsync(CancellationToken cancellationToken)
    {
        if (!options.Value.SeedDefaultTestDevice || string.IsNullOrWhiteSpace(options.Value.DefaultTestDeviceKey))
        {
            return;
        }

        var keyHash = deviceKeyHasher.Hash(options.Value.DefaultTestDeviceKey);
        if (await repository.DeviceKeyHashExistsAsync(keyHash, cancellationToken))
        {
            return;
        }

        var carId = options.Value.DefaultTestCarId ?? Guid.Parse("11111111-1111-1111-1111-111111111111");
        var deviceResult = TelematicsDevice.Create(
            keyHash,
            "ESP32 Test Unit 1",
            TelematicsDeviceProtocol.Http,
            carId);

        if (!deviceResult.IsSuccess)
        {
            return;
        }

        await repository.AddDeviceAsync(deviceResult.Value!, cancellationToken);
        await repository.AddStateAsync(
            DeviceState.Create(deviceResult.Value!.Id, deviceResult.Value.CarId, DateTimeOffset.UtcNow),
            cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<Result<DeviceResponse>> RegisterDeviceAsync(
        RegisterDeviceRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.DeviceKey))
        {
            return Result.Failure<DeviceResponse>(
                Error.Validation("TelematicsDevice.InvalidDeviceKey", "deviceKey must not be empty"));
        }

        if (!Enum.TryParse<TelematicsDeviceProtocol>(request.Protocol, true, out var protocol))
        {
            return Result.Failure<DeviceResponse>(
                Error.Validation("TelematicsDevice.InvalidProtocol", "protocol must be HTTP or MQTT"));
        }

        var keyHash = deviceKeyHasher.Hash(request.DeviceKey);
        if (await repository.DeviceKeyHashExistsAsync(keyHash, cancellationToken))
        {
            return Result.Failure<DeviceResponse>(
                Error.Conflict("TelematicsDevice.DuplicateDeviceKey", "deviceKey already exists"));
        }

        var deviceResult = TelematicsDevice.Create(keyHash, request.Name, protocol, request.CarId);
        if (!deviceResult.IsSuccess)
        {
            return Result.Failure<DeviceResponse>(deviceResult.Error);
        }

        await repository.AddDeviceAsync(deviceResult.Value!, cancellationToken);
        await repository.AddStateAsync(DeviceState.Create(deviceResult.Value!.Id, deviceResult.Value.CarId, DateTimeOffset.UtcNow), cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return MapDevice(deviceResult.Value);
    }

    public async Task<Result<DeviceResponse>> AssignDeviceToCarAsync(
        Guid deviceId,
        AssignDeviceCarRequest request,
        CancellationToken cancellationToken)
    {
        var device = await repository.GetDeviceByIdAsync(deviceId, cancellationToken);
        if (device is null)
        {
            return Result.Failure<DeviceResponse>(
                Error.NotFound("TelematicsDevice.NotFound", "device was not found"));
        }

        var assignResult = device.AssignCar(request.CarId);
        if (!assignResult.IsSuccess)
        {
            return Result.Failure<DeviceResponse>(assignResult.Error);
        }

        var state = await repository.GetStateByDeviceIdAsync(device.Id, cancellationToken)
            ?? DeviceState.Create(device.Id, device.CarId, DateTimeOffset.UtcNow);
        state.ApplyHeartbeat(device.CarId, DateTimeOffset.UtcNow);

        await repository.SaveChangesAsync(cancellationToken);
        return MapDevice(device);
    }

    public async Task<Result<TelemetryAcceptedResponse>> IngestTelemetryAsync(
        string? deviceKey,
        TelemetryIngestRequest request,
        CancellationToken cancellationToken)
    {
        var deviceResult = await GetActiveDeviceByKeyAsync<TelemetryAcceptedResponse>(deviceKey, cancellationToken);
        if (!deviceResult.IsSuccess)
        {
            return Result.Failure<TelemetryAcceptedResponse>(deviceResult.Error);
        }

        var device = deviceResult.Value!;
        var receivedAtUtc = DateTimeOffset.UtcNow;
        var packetResult = TelemetryPacket.Create(
            device.Id,
            device.CarId,
            request.DeviceTimestampUtc,
            receivedAtUtc,
            request.Latitude,
            request.Longitude,
            request.GpsSpeedKmh,
            request.HeadingDegrees,
            request.AltitudeMeters,
            request.Satellites,
            request.Hdop,
            request.GpsFix,
            request.BatteryVoltage,
            request.FuelLevelPercent,
            request.OdometerKm,
            request.GsmSignalLevel,
            request.CanSpeedKmh,
            request.IgnitionOn,
            request);

        if (!packetResult.IsSuccess)
        {
            return Result.Failure<TelemetryAcceptedResponse>(packetResult.Error);
        }

        var packet = packetResult.Value!;
        device.MarkSeen(receivedAtUtc);

        var state = await repository.GetStateByDeviceIdAsync(device.Id, cancellationToken);
        if (state is null)
        {
            state = DeviceState.Create(device.Id, device.CarId, receivedAtUtc);
            await repository.AddStateAsync(state, cancellationToken);
        }

        state.ApplyTelemetry(packet);

        await repository.AddPacketAsync(packet, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        await eventPublisher.PublishTelemetryReceivedAsync(packet, cancellationToken);

        return new TelemetryAcceptedResponse(true, packet.Id, packet.ReceivedAtUtc);
    }

    public async Task<Result<HeartbeatResponse>> HeartbeatAsync(
        string? deviceKey,
        HeartbeatRequest request,
        CancellationToken cancellationToken)
    {
        var deviceResult = await GetActiveDeviceByKeyAsync<HeartbeatResponse>(deviceKey, cancellationToken);
        if (!deviceResult.IsSuccess)
        {
            return Result.Failure<HeartbeatResponse>(deviceResult.Error);
        }

        var device = deviceResult.Value!;
        var nowUtc = DateTimeOffset.UtcNow;
        device.MarkSeen(nowUtc);

        var state = await repository.GetStateByDeviceIdAsync(device.Id, cancellationToken);
        if (state is null)
        {
            state = DeviceState.Create(device.Id, device.CarId, nowUtc);
            await repository.AddStateAsync(state, cancellationToken);
        }

        state.ApplyHeartbeat(device.CarId, nowUtc);

        await repository.SaveChangesAsync(cancellationToken);
        return new HeartbeatResponse(true, nowUtc);
    }

    public async Task<Result<DeviceStateResponse>> GetDeviceStateAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        var state = await repository.GetStateByDeviceIdAsync(deviceId, cancellationToken);
        return state is null
            ? Result.Failure<DeviceStateResponse>(Error.NotFound("DeviceState.NotFound", "device state was not found"))
            : MapState(state);
    }

    public async Task<Result<DeviceStateResponse>> GetCarStateAsync(Guid carId, CancellationToken cancellationToken)
    {
        var state = await repository.GetStateByCarIdAsync(carId, cancellationToken);
        return state is null
            ? Result.Failure<DeviceStateResponse>(Error.NotFound("DeviceState.NotFound", "car state was not found"))
            : MapState(state);
    }

    public async Task<Result<PagedResponse<TelemetryPacketResponse>>> GetPacketsAsync(
        Guid deviceId,
        Guid? carId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var result = await repository.GetPacketsAsync(deviceId, carId, fromUtc, toUtc, page, pageSize, cancellationToken);
        var items = result.Items.Select(MapPacket).ToList();
        return new PagedResponse<TelemetryPacketResponse>(items, page, pageSize, result.TotalCount);
    }

    public async Task<Result<DeviceCommandResponse>> CreateCommandAsync(
        Guid deviceId,
        CreateDeviceCommandRequest request,
        CancellationToken cancellationToken)
    {
        var device = await repository.GetDeviceByIdAsync(deviceId, cancellationToken);
        if (device is null)
        {
            return Result.Failure<DeviceCommandResponse>(
                Error.NotFound("TelematicsDevice.NotFound", "device was not found"));
        }

        if (!Enum.TryParse<DeviceCommandType>(request.Type, true, out var type))
        {
            return Result.Failure<DeviceCommandResponse>(
                Error.Validation("DeviceCommand.InvalidType", "command type is not supported"));
        }

        var payloadJson = request.Payload.ValueKind == JsonValueKind.Undefined
            ? "{}"
            : request.Payload.GetRawText();

        var commandResult = DeviceCommand.Create(deviceId, type, payloadJson, DateTimeOffset.UtcNow, request.ExpiresAtUtc);
        if (!commandResult.IsSuccess)
        {
            return Result.Failure<DeviceCommandResponse>(commandResult.Error);
        }

        await repository.AddCommandAsync(commandResult.Value!, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return MapCommand(commandResult.Value!);
    }

    public async Task<Result<IReadOnlyList<PendingDeviceCommandResponse>>> GetPendingCommandsAsync(
        string? deviceKey,
        CancellationToken cancellationToken)
    {
        var deviceResult = await GetActiveDeviceByKeyAsync<IReadOnlyList<PendingDeviceCommandResponse>>(deviceKey, cancellationToken);
        if (!deviceResult.IsSuccess)
        {
            return Result.Failure<IReadOnlyList<PendingDeviceCommandResponse>>(deviceResult.Error);
        }

        var nowUtc = DateTimeOffset.UtcNow;
        var commands = await repository.GetPendingCommandsAsync(deviceResult.Value!.Id, nowUtc, cancellationToken);
        var responses = new List<PendingDeviceCommandResponse>();

        foreach (var command in commands)
        {
            if (command.IsExpired(nowUtc))
            {
                command.MarkExpired();
                continue;
            }

            command.MarkDelivered(nowUtc);
            responses.Add(new PendingDeviceCommandResponse(command.Id, command.Type.ToString(), ParsePayload(command.PayloadJson)));
        }

        await repository.SaveChangesAsync(cancellationToken);
        return responses;
    }

    public async Task<Result> AcknowledgeCommandAsync(
        string? deviceKey,
        Guid commandId,
        AcknowledgeDeviceCommandRequest request,
        CancellationToken cancellationToken)
    {
        var deviceResult = await GetActiveDeviceByKeyAsync<object>(deviceKey, cancellationToken);
        if (!deviceResult.IsSuccess)
        {
            return Result.Failure(deviceResult.Error);
        }

        var command = await repository.GetCommandByIdAsync(commandId, cancellationToken);
        if (command is null || command.DeviceId != deviceResult.Value!.Id)
        {
            return Result.Failure(Error.NotFound("DeviceCommand.NotFound", "command was not found"));
        }

        var ackResult = command.Acknowledge(request.Success, request.Message, DateTimeOffset.UtcNow);
        if (!ackResult.IsSuccess)
        {
            return ackResult;
        }

        await repository.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private async Task<Result<TelematicsDevice>> GetActiveDeviceByKeyAsync<TResponse>(
        string? deviceKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(deviceKey))
        {
            return Result.Failure<TelematicsDevice>(
                Error.NotFound("TelematicsDevice.DeviceKeyMissing", "X-Device-Key header is required"));
        }

        var device = await repository.GetDeviceByKeyHashAsync(deviceKeyHasher.Hash(deviceKey), cancellationToken);
        if (device is null)
        {
            return Result.Failure<TelematicsDevice>(
                Error.NotFound("TelematicsDevice.NotFound", "device was not found"));
        }

        var activeResult = device.EnsureCanAcceptTelemetry();
        return activeResult.IsSuccess
            ? device
            : Result.Failure<TelematicsDevice>(activeResult.Error);
    }

    private DeviceStateResponse MapState(DeviceState state)
    {
        var timeout = TimeSpan.FromSeconds(options.Value.OnlineTimeoutSeconds);
        var isOnline = state.LastSeenAtUtc is not null && DateTimeOffset.UtcNow - state.LastSeenAtUtc <= timeout;
        return new DeviceStateResponse(
            state.DeviceId,
            state.CarId,
            isOnline,
            state.LastSeenAtUtc,
            state.LastLatitude,
            state.LastLongitude,
            state.LastSpeedKmh,
            state.GpsFix);
    }

    private static DeviceResponse MapDevice(TelematicsDevice device)
    {
        return new DeviceResponse(
            device.Id,
            device.CarId,
            device.Name,
            device.Protocol.ToString(),
            device.Status.ToString(),
            device.LastSeenAtUtc);
    }

    private static TelemetryPacketResponse MapPacket(TelemetryPacket packet)
    {
        return new TelemetryPacketResponse(
            packet.Id,
            packet.DeviceId,
            packet.CarId,
            packet.DeviceTimestampUtc,
            packet.ReceivedAtUtc,
            packet.Latitude,
            packet.Longitude,
            packet.GpsSpeedKmh,
            packet.GpsFix,
            packet.Satellites,
            packet.GsmSignalLevel,
            packet.BatteryVoltage,
            packet.FuelLevelPercent,
            packet.OdometerKm,
            packet.CanSpeedKmh,
            packet.IgnitionOn);
    }

    private static DeviceCommandResponse MapCommand(DeviceCommand command)
    {
        return new DeviceCommandResponse(
            command.Id,
            command.Type.ToString(),
            ParsePayload(command.PayloadJson),
            command.Status.ToString(),
            command.CreatedAtUtc,
            command.ExpiresAtUtc);
    }

    private static JsonElement ParsePayload(string payloadJson)
    {
        return JsonDocument.Parse(payloadJson).RootElement.Clone();
    }
}
