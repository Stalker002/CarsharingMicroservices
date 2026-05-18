using CarService.Domain.Entities;
using CarService.Domain.SpecificationParams;
using Shared.Abstraction;

namespace CarService.Domain.Specification;

public class CarDamageReportFilterSpecification(CarDamageReportFilterParams @params) : BaseSpecification<CarDamageReportEntity>(data =>
    (!@params.CarId.HasValue || data.CarId == @params.CarId.Value)
    && (!@params.TripId.HasValue || data.TripId == @params.TripId.Value)
    && (!@params.Status.HasValue || data.Status == @params.Status.Value)
    && (!@params.CreatedAt.HasValue || data.CreatedAt > @params.CreatedAt.Value));