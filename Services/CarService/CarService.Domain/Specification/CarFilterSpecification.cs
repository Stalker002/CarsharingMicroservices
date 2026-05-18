using CarService.Domain.Entities;
using CarService.Domain.SpecificationParams;
using Shared.Abstraction;

namespace CarService.Domain.Specification;

public class CarFilterSpecification(CarFilterParams @params) : BaseSpecification<CarEntity>(data =>
    (!@params.Status.HasValue || data.Status == @params.Status.Value)
    && (!@params.CreatedAt.HasValue || data.CreatedAt > @params.CreatedAt.Value)
    && (!@params.UpdatedAt.HasValue || data.UpdatedAt > @params.UpdatedAt.Value));