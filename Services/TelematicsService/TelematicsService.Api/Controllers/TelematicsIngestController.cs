using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TelematicsService.Application.Contracts.Requests;
using TelematicsService.Application.Options;
using TelematicsService.Application.Services;

namespace TelematicsService.Api.Controllers;

[Route("api/telematics")]
public class TelematicsIngestController(
    TelematicsApplicationService telematicsService,
    IOptions<TelematicsOptions> options) : ApiControllerBase
{
    [HttpGet("health")]
    public ActionResult Health()
    {
        return Ok(new
        {
            service = "TelematicsService",
            status = "Healthy",
            storage = options.Value.UseInMemoryStorage ? "InMemory" : "PostgreSQL",
            utcNow = DateTimeOffset.UtcNow
        });
    }

    [HttpPost("ingest/http")]
    public async Task<ActionResult> IngestHttpTelemetry(
        [FromHeader(Name = "X-Device-Key")] string? deviceKey,
        [FromBody] TelemetryIngestRequest request,
        CancellationToken cancellationToken)
    {
        var result = await telematicsService.IngestTelemetryAsync(deviceKey, request, cancellationToken);
        if (!result.IsSuccess)
        {
            return FromResult(result);
        }

        return Accepted(result.Value);
    }

    [HttpPost("heartbeat")]
    public async Task<ActionResult> Heartbeat(
        [FromHeader(Name = "X-Device-Key")] string? deviceKey,
        [FromBody] HeartbeatRequest request,
        CancellationToken cancellationToken)
    {
        var result = await telematicsService.HeartbeatAsync(deviceKey, request, cancellationToken);
        return FromResult(result);
    }

    [HttpGet("cars/{carId:guid}/state")]
    public async Task<ActionResult> GetCarState(Guid carId, CancellationToken cancellationToken)
    {
        var result = await telematicsService.GetCarStateAsync(carId, cancellationToken);
        return FromResult(result);
    }
}
