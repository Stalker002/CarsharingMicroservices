namespace CarService.Domain.SpecificationParams;

public record FuelLevelSnapshotFilterParams()
{
    public Guid? CarId { get; init; }
    public DateTimeOffset? RecordedAt { get; init; }
}