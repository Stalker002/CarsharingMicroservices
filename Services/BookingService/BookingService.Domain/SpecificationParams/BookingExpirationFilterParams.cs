using Shared.Enums;

namespace BookingService.Domain.SpecificationParams;

public record BookingExpirationFilterParams()
{
    public BookingExpirationStatusEnum? Status { get; init; }
    public Guid? BookingId { get; init; }
    public Guid? ClientId { get; init; }
    public Guid? CarId { get; init; }
    public DateTimeOffset? CreatedAt { get; init; }
}