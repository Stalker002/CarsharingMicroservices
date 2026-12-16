using System.Collections.Concurrent;

namespace CarService.Services;

public sealed record CarLiveTelemetryState(
    Guid CarId,
    Guid DeviceId,
    double? Latitude,
    double? Longitude,
    decimal? SpeedKmh,
    bool GpsFix,
    DateTimeOffset LastTelemetryAtUtc);

public interface ICarTelemetryStateStore
{
    void Upsert(CarLiveTelemetryState state);
    CarLiveTelemetryState? GetByCarId(Guid carId);
    IReadOnlyCollection<CarLiveTelemetryState> GetAll();
}

/// <summary>
/// Thread-safe in-memory store holding latest live telemetry received via RabbitMQ per CarId.
/// </summary>
public sealed class InMemoryCarTelemetryStateStore : ICarTelemetryStateStore
{
    private readonly ConcurrentDictionary<Guid, CarLiveTelemetryState> _states = new();

    public void Upsert(CarLiveTelemetryState state)
    {
        _states.AddOrUpdate(
            state.CarId,
            state,
            (_, existing) => state.LastTelemetryAtUtc >= existing.LastTelemetryAtUtc ? state : existing);
    }

    public CarLiveTelemetryState? GetByCarId(Guid carId)
    {
        return _states.TryGetValue(carId, out var state) ? state : null;
    }

    public IReadOnlyCollection<CarLiveTelemetryState> GetAll()
    {
        return _states.Values.ToList();
    }
}
