using CarService.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarService.Controllers;

[ApiController]
[Route("api/cars")]
public sealed class CarTelemetryController(ICarTelemetryStateStore stateStore) : ControllerBase
{
    [HttpGet("telemetry/health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            service = "CarService",
            status = "Healthy",
            trackedCars = stateStore.GetAll().Count,
            utcNow = DateTimeOffset.UtcNow
        });
    }

    [HttpGet("telemetry")]
    public IActionResult GetAllTrackedTelemetry()
    {
        return Ok(stateStore.GetAll());
    }

    [HttpGet("{carId:guid}/telemetry")]
    public IActionResult GetCarTelemetry(Guid carId)
    {
        var state = stateStore.GetByCarId(carId);
        return state is null ? NotFound() : Ok(state);
    }
}
