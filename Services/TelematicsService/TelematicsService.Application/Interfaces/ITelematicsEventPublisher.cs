using TelematicsService.Domain.Entities;

namespace TelematicsService.Application.Interfaces;

public interface ITelematicsEventPublisher
{
    Task PublishTelemetryReceivedAsync(TelemetryPacket packet, CancellationToken cancellationToken);
}
