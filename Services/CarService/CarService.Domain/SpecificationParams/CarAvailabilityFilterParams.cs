namespace CarService.Domain.SpecificationParams;

public record CarAvailabilityFilterParams()
{
    public Guid? CarId { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
}