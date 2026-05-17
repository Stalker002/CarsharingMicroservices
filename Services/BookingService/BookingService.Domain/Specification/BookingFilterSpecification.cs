using BookingService.Domain.Entities;
using BookingService.Domain.SpecificationParams;
using Shared.Abstraction;

namespace BookingService.Domain.Specification;

public class BookingFilterSpecification(BookingFilterParams @params) : BaseSpecification<BookingEntity>(data =>
    (!@params.ClientId.HasValue || data.ClientId == @params.ClientId.Value)
    && (!@params.CarId.HasValue || data.CarId == @params.CarId.Value)
    && (!@params.Status.HasValue || data.Status == @params.Status.Value)
    && (!@params.CreatedAt.HasValue || data.CreatedAt > @params.CreatedAt.Value)
    && (!@params.UpdatedAt.HasValue || data.UpdatedAt > @params.UpdatedAt.Value)
    && (!@params.ExpiresTime.HasValue || data.ExpiresTime > @params.ExpiresTime.Value));