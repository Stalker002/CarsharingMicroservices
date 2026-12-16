using Microsoft.AspNetCore.Mvc;
using TelematicsService.Application.Contracts.Requests;
using TelematicsService.Application.Services;

namespace TelematicsService.Api.Controllers;

[Route("api/telematics")]
public class DeviceCommandsController(TelematicsApplicationService telematicsService) : ApiControllerBase
{
    [HttpPost("devices/{deviceId:guid}/commands")]
    public async Task<ActionResult> CreateCommand(
        Guid deviceId,
        [FromBody] CreateDeviceCommandRequest request,
        CancellationToken cancellationToken)
    {
        var result = await telematicsService.CreateCommandAsync(deviceId, request, cancellationToken);
        return FromCreatedResult(result);
    }

    [HttpGet("device/commands/pending")]
    public async Task<ActionResult> GetPendingCommands(
        [FromHeader(Name = "X-Device-Key")] string? deviceKey,
        CancellationToken cancellationToken)
    {
        var result = await telematicsService.GetPendingCommandsAsync(deviceKey, cancellationToken);
        return FromResult(result);
    }

    [HttpPost("device/commands/{commandId:guid}/ack")]
    public async Task<ActionResult> AcknowledgeCommand(
        [FromHeader(Name = "X-Device-Key")] string? deviceKey,
        Guid commandId,
        [FromBody] AcknowledgeDeviceCommandRequest request,
        CancellationToken cancellationToken)
    {
        var result = await telematicsService.AcknowledgeCommandAsync(deviceKey, commandId, request, cancellationToken);
        return FromResult(result);
    }
}
