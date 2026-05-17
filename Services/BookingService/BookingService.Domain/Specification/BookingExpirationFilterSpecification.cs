using BookingService.Domain.Entities;
using BookingService.Domain.SpecificationParams;
using Shared.Abstraction;

namespace BookingService.Domain.Specification;

public class BookingExpirationFilterSpecification(BookingExpirationFilterParams @params) : BaseSpecification<BookingExpirationEntity>(data =>
    (!@params.Status.HasValue || data.Status == @params.Status.Value)
    && (!@params.CarId.HasValue || data.CarId == @params.CarId.Value)
    && (!@params.ClientId.HasValue || data.ClientId == @params.ClientId.Value)
    && (!@params.BookingId.HasValue || data.BookingId == @params.BookingId.Value)
    && (!@params.CreatedAt.HasValue || data.CreatedAt > @params.CreatedAt.Value));