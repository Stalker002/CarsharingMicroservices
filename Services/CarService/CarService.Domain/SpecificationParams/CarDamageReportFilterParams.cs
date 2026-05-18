using Shared.Enums;

namespace CarService.Domain.SpecificationParams;

public record CarDamageReportFilterParams()
{
    public Guid? CarId { get; init; }
    public Guid? TripId { get; init; }
    public CarDamageReportStatusEnum? Status { get; init; }
    public DateTimeOffset? CreatedAt { get; init; }
}