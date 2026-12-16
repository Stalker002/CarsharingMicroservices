using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using TelematicsService.Application.Contracts.Responses;

namespace TelematicsService.Tests;

public class TelematicsApiIntegrationTests : IClassFixture<TelematicsApiIntegrationTests.InMemoryApiFactory>
{
    private readonly HttpClient _client;

    public TelematicsApiIntegrationTests(InMemoryApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    public sealed class InMemoryApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("Telematics:UseInMemoryStorage", "true");
            builder.UseSetting("Telematics:SeedDefaultTestDevice", "true");
            builder.UseSetting("Telematics:DefaultTestDeviceKey", "esp32-test-001");
            builder.UseSetting("RabbitMq:Enabled", "false");
        }
    }

    [Fact]
    public async Task HealthAndSeededDevice_ReturnExpectedPayload()
    {
        var healthResp = await _client.GetAsync("/api/telematics/health");
        Assert.Equal(HttpStatusCode.OK, healthResp.StatusCode);

        var health = await healthResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("InMemory", health.GetProperty("storage").GetString());

        var devices = await _client.GetFromJsonAsync<List<DeviceResponse>>("/api/telematics/devices");
        Assert.NotNull(devices);
        Assert.NotEmpty(devices);
    }

    [Fact]
    public async Task IngestTelemetry_WithoutDeviceKey_ReturnsNotFoundError()
    {
        var resp = await _client.PostAsJsonAsync("/api/telematics/ingest/http", new { gpsFix = false });
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task FullTelemetryAndCommandCycle_WorksOverHttp()
    {
        var deviceKey = $"esp32-it-{Guid.NewGuid():N}";
        var carId = Guid.NewGuid();

        var regResp = await _client.PostAsJsonAsync("/api/telematics/devices", new
        {
            deviceKey,
            name = "IT Bench ESP32",
            protocol = "HTTP",
            carId
        });
        Assert.Equal(HttpStatusCode.Created, regResp.StatusCode);
        var device = await regResp.Content.ReadFromJsonAsync<DeviceResponse>();
        Assert.NotNull(device);

        using var ingestReq = new HttpRequestMessage(HttpMethod.Post, "/api/telematics/ingest/http")
        {
            Content = JsonContent.Create(new
            {
                latitude = 53.9023,
                longitude = 27.5619,
                gpsSpeedKmh = 38.5,
                satellites = 8,
                gpsFix = true,
                batteryVoltage = 12.7,
                fuelLevelPercent = 70.0,
                canSpeedKmh = 39.0,
                ignitionOn = true,
                gsmSignalLevel = 22
            })
        };
        ingestReq.Headers.Add("X-Device-Key", deviceKey);
        var ingestResp = await _client.SendAsync(ingestReq);
        Assert.Equal(HttpStatusCode.Accepted, ingestResp.StatusCode);

        var stateResp = await _client.GetAsync($"/api/telematics/cars/{carId}/state");
        Assert.Equal(HttpStatusCode.OK, stateResp.StatusCode);
        var state = await stateResp.Content.ReadFromJsonAsync<DeviceStateResponse>();
        Assert.NotNull(state);
        Assert.True(state!.GpsFix);
        Assert.True(state.IsOnline);

        var cmdResp = await _client.PostAsJsonAsync($"/api/telematics/devices/{device!.Id}/commands", new
        {
            type = "UnlockDoors",
            payload = new { }
        });
        Assert.Equal(HttpStatusCode.Created, cmdResp.StatusCode);

        using var pollReq = new HttpRequestMessage(HttpMethod.Get, "/api/telematics/device/commands/pending");
        pollReq.Headers.Add("X-Device-Key", deviceKey);
        var pollResp = await _client.SendAsync(pollReq);
        Assert.Equal(HttpStatusCode.OK, pollResp.StatusCode);
        var pending = await pollResp.Content.ReadFromJsonAsync<List<PendingDeviceCommandResponse>>();
        Assert.NotNull(pending);
        Assert.Single(pending!);

        using var ackReq = new HttpRequestMessage(HttpMethod.Post, $"/api/telematics/device/commands/{pending![0].Id}/ack")
        {
            Content = JsonContent.Create(new { success = true, message = "Unlocked" })
        };
        ackReq.Headers.Add("X-Device-Key", deviceKey);
        var ackResp = await _client.SendAsync(ackReq);
        Assert.Equal(HttpStatusCode.NoContent, ackResp.StatusCode);
    }
}
