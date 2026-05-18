namespace CarService.Domain.SpecificationParams;

public record CarLocationSnapshotFilterParams()
{
    public Guid? CarId { get; init; }
    public DateTimeOffset? RecordedAt { get; init; }
    public DateTimeOffset? ReceivedAt { get; init; }
}