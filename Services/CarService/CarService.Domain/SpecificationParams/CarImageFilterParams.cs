using Shared.Enums;

namespace CarService.Domain.SpecificationParams;

public record CarImageFilterParams()
{
    public Guid? CarId { get; init; }
    public Guid? FileId { get; init; }
    public CarImageTypeEnum? Type { get; init; }
    public DateTimeOffset? CreatedAt { get; init; }
}