using Microsoft.AspNetCore.Mvc;
using TelematicsService.Application.Contracts.Requests;
using TelematicsService.Application.Services;

namespace TelematicsService.Api.Controllers;

[Route("api/telematics/devices")]
public class TelematicsDevicesController(TelematicsApplicationService telematicsService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult> GetDevices(CancellationToken cancellationToken)
    {
        var devices = await telematicsService.GetDevicesAsync(cancellationToken);
        return Ok(devices);
    }

    [HttpPost]
    public async Task<ActionResult> RegisterDevice(
        [FromBody] RegisterDeviceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await telematicsService.RegisterDeviceAsync(request, cancellationToken);
        return FromCreatedResult(result);
    }

    [HttpPut("{deviceId:guid}/car")]
    public async Task<ActionResult> AssignCar(
        Guid deviceId,
        [FromBody] AssignDeviceCarRequest request,
        CancellationToken cancellationToken)
    {
        var result = await telematicsService.AssignDeviceToCarAsync(deviceId, request, cancellationToken);
        return FromResult(result);
    }

    [HttpGet("{deviceId:guid}/state")]
    public async Task<ActionResult> GetDeviceState(Guid deviceId, CancellationToken cancellationToken)
    {
        var result = await telematicsService.GetDeviceStateAsync(deviceId, cancellationToken);
        return FromResult(result);
    }

    [HttpGet("{deviceId:guid}/packets")]
    public async Task<ActionResult> GetPackets(
        Guid deviceId,
        [FromQuery] Guid? carId,
        [FromQuery] DateTimeOffset? fromUtc,
        [FromQuery] DateTimeOffset? toUtc,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await telematicsService.GetPacketsAsync(deviceId, carId, fromUtc, toUtc, page, pageSize, cancellationToken);
        return FromResult(result);
    }
}
