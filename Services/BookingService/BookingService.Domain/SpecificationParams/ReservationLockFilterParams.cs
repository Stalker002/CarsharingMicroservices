using Shared.Enums;

namespace BookingService.Domain.SpecificationParams;

public record ReservationLockFilterParams()
{
    public ReservationLockStatusEnum? Status { get; init; }
    public Guid? CarId { get; init; }
    public Guid? ClientId { get; init; }
    public Guid? BookingId { get; init; }
    public DateTimeOffset? ExpiresAt { get; init; }
}