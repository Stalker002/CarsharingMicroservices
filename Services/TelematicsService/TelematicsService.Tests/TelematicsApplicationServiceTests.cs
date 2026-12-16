using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TelematicsService.Application.Contracts.Requests;
using TelematicsService.Application.Options;
using TelematicsService.Application.Services;
using TelematicsService.Domain.Enums;
using TelematicsService.Infrastructure.Messaging;
using TelematicsService.Infrastructure.Repositories;
using TelematicsService.Infrastructure.Security;

namespace TelematicsService.Tests;

public class TelematicsApplicationServiceTests
{
    private static TelematicsApplicationService CreateService(TelematicsOptions? customOptions = null)
    {
        var options = Options.Create(customOptions ?? new TelematicsOptions
        {
            UseInMemoryStorage = true,
            OnlineTimeoutSeconds = 90
        });

        return new TelematicsApplicationService(
            new InMemoryTelematicsRepository(),
            new Sha256DeviceKeyHasher(),
            new LoggingTelematicsEventPublisher(NullLogger<LoggingTelematicsEventPublisher>.Instance),
            options);
    }

    [Fact]
    public async Task RegisterDevice_DuplicateKey_ReturnsConflict()
    {
        var svc = CreateService();
        var req = new RegisterDeviceRequest("esp32-key-1", "Unit 1", "HTTP", null);

        var first = await svc.RegisterDeviceAsync(req, CancellationToken.None);
        var second = await svc.RegisterDeviceAsync(req, CancellationToken.None);

        Assert.True(first.IsSuccess);
        Assert.False(second.IsSuccess);
        Assert.Equal("TelematicsDevice.DuplicateDeviceKey", second.Error.Code);
    }

    [Fact]
    public async Task IngestTelemetry_And_CommandsFlow_WorksEndToEnd()
    {
        var svc = CreateService();
        var carId = Guid.NewGuid();
        var reg = await svc.RegisterDeviceAsync(new RegisterDeviceRequest("esp32-key-2", "Unit 2", "HTTP", carId), CancellationToken.None);
        Assert.True(reg.IsSuccess);

        var ingest = await svc.IngestTelemetryAsync(
            "esp32-key-2",
            new TelemetryIngestRequest(
                DateTimeOffset.UtcNow,
                53.9023,
                27.5619,
                null,
                null,
                215m,
                8,
                1.2m,
                true,
                12.6m,
                65m,
                10000m,
                21,
                52.0m,
                true),
            CancellationToken.None);

        Assert.True(ingest.IsSuccess);
        Assert.True(ingest.Value!.Accepted);

        var state = await svc.GetCarStateAsync(carId, CancellationToken.None);
        Assert.True(state.IsSuccess);
        Assert.True(state.Value!.IsOnline);
        Assert.Equal(52.0m, state.Value.LastSpeedKmh);

        var emptyPayload = System.Text.Json.JsonDocument.Parse("{}").RootElement;
        var cmdResult = await svc.CreateCommandAsync(
            reg.Value!.Id,
            new CreateDeviceCommandRequest(nameof(DeviceCommandType.EnableEngine), emptyPayload, null),
            CancellationToken.None);
        Assert.True(cmdResult.IsSuccess);

        var pending = await svc.GetPendingCommandsAsync("esp32-key-2", CancellationToken.None);
        Assert.True(pending.IsSuccess);
        Assert.Single(pending.Value!);
        Assert.Equal("EnableEngine", pending.Value![0].Type);

        var ack = await svc.AcknowledgeCommandAsync(
            "esp32-key-2",
            pending.Value![0].Id,
            new AcknowledgeDeviceCommandRequest(true, "Engine enabled"),
            CancellationToken.None);
        Assert.True(ack.IsSuccess);
    }
}
