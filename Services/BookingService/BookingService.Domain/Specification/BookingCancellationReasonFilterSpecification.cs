using BookingService.Domain.Entities;
using BookingService.Domain.SpecificationParams;
using Shared.Abstraction;

namespace BookingService.Domain.Specification;

public class BookingCancellationReasonFilterSpecification(BookingCancellationReasonFilterParams @params)
    : BaseSpecification<BookingCancellationReasonEntity>(data =>
        (!@params.CreatedAt.HasValue || data.CreatedAt > @params.CreatedAt.Value));