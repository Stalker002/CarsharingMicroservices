using Microsoft.Extensions.Logging;
using TelematicsService.Application.Interfaces;
using TelematicsService.Domain.Entities;

namespace TelematicsService.Infrastructure.Messaging;

/// <summary>
/// No-op event publisher that logs telemetry events when RabbitMQ is disabled (e.g., local Wokwi tests).
/// </summary>
public sealed class LoggingTelematicsEventPublisher(
    ILogger<LoggingTelematicsEventPublisher> logger) : ITelematicsEventPublisher
{
    public Task PublishTelemetryReceivedAsync(TelemetryPacket packet, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "TelemetryReceived (local log, RabbitMQ disabled): packet={PacketId} device={DeviceId} car={CarId} fix={GpsFix} lat={Lat} lon={Lon} spd={Speed} Vbat={Battery}",
            packet.Id,
            packet.DeviceId,
            packet.CarId,
            packet.GpsFix,
            packet.Latitude,
            packet.Longitude,
            packet.GpsSpeedKmh ?? packet.CanSpeedKmh,
            packet.BatteryVoltage);

        return Task.CompletedTask;
    }
}
