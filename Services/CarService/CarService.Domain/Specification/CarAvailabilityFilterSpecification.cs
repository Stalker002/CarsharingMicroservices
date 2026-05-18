using CarService.Domain.Entities;
using CarService.Domain.SpecificationParams;
using Shared.Abstraction;

namespace CarService.Domain.Specification;

public class CarAvailabilityFilterSpecification(CarAvailabilityFilterParams @params) : BaseSpecification<CarAvailabilityEntity>(data =>
    (!@params.CarId.HasValue || data.CarId == @params.CarId.Value)
    && (!@params.UpdatedAt.HasValue || data.UpdatedAt > @params.UpdatedAt.Value));