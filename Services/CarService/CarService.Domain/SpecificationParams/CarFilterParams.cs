using Shared.Enums;

namespace CarService.Domain.SpecificationParams;

public record CarFilterParams
{
    public CarStatusEnum? Status { get; init; }
    public DateTimeOffset? CreatedAt { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
}