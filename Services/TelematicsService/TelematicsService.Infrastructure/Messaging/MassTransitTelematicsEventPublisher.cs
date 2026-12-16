using MassTransit;
using Shared.Contracts.Telematics;
using TelematicsService.Application.Interfaces;
using TelematicsService.Domain.Entities;

namespace TelematicsService.Infrastructure.Messaging;

public class MassTransitTelematicsEventPublisher(IPublishEndpoint publishEndpoint) : ITelematicsEventPublisher
{
    public Task PublishTelemetryReceivedAsync(TelemetryPacket packet, CancellationToken cancellationToken)
    {
        var @event = new TelemetryReceivedEvent(
            Guid.NewGuid(),
            packet.ReceivedAtUtc,
            packet.DeviceId,
            packet.CarId,
            packet.Latitude,
            packet.Longitude,
            packet.GpsSpeedKmh,
            packet.GpsFix);

        return publishEndpoint.Publish(@event, cancellationToken);
    }
}
