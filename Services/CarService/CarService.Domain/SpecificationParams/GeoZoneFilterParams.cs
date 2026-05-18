using Shared.Enums;

namespace CarService.Domain.SpecificationParams;

public record GeoZoneFilterParams()
{
    public GeoZoneTypeEnum? Type { get; init; }
    public DateTimeOffset? CreatedAt { get; init; }
}