using CarService.Services;
using MassTransit;
using Shared.Contracts.Telematics;

namespace CarService.Consumers;

/// <summary>
/// Consumes TelemetryReceivedEvent published by TelematicsService and updates CarService live telemetry cache.
/// </summary>
public sealed class TelemetryReceivedConsumer(
    ICarTelemetryStateStore stateStore,
    ILogger<TelemetryReceivedConsumer> logger) : IConsumer<TelemetryReceivedEvent>
{
    public Task Consume(ConsumeContext<TelemetryReceivedEvent> context)
    {
        var message = context.Message;
        if (message.CarId is null || message.CarId == Guid.Empty)
        {
            logger.LogDebug(
                "Ignoring TelemetryReceivedEvent {EventId}: device {DeviceId} is not assigned to a car.",
                message.EventId,
                message.DeviceId);
            return Task.CompletedTask;
        }

        var snapshot = new CarLiveTelemetryState(
            message.CarId.Value,
            message.DeviceId,
            message.Latitude,
            message.Longitude,
            message.SpeedKmh,
            message.GpsFix,
            message.OccurredAtUtc);

        stateStore.Upsert(snapshot);

        logger.LogInformation(
            "Updated CarService live state for car={CarId} from device={DeviceId}: fix={GpsFix} lat={Lat} lon={Lon} spd={Speed}",
            snapshot.CarId,
            snapshot.DeviceId,
            snapshot.GpsFix,
            snapshot.Latitude,
            snapshot.Longitude,
            snapshot.SpeedKmh);

        return Task.CompletedTask;
    }
}
