namespace BookingService.Domain.SpecificationParams;

public record BookingCancellationReasonFilterParams
{
    public DateTimeOffset? CreatedAt { get; init; }
}