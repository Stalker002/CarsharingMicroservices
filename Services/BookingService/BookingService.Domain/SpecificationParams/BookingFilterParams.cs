using Shared.Enums;

namespace BookingService.Domain.SpecificationParams;

public record BookingFilterParams
{
    public Guid? ClientId { get; init; }
    public Guid? CarId { get; init; }
    public BookingStatusEnum? Status { get; init; }
    public DateTimeOffset? CreatedAt { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
    public DateTimeOffset? ExpiresTime { get; init; }
}