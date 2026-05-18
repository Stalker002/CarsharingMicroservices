using CarService.Domain.Entities;
using CarService.Domain.SpecificationParams;
using Shared.Abstraction;

namespace CarService.Domain.Specification;

public class CarImageFilterSpecification(CarImageFilterParams @params) : BaseSpecification<CarImageEntity>(data =>
    (!@params.CarId.HasValue || data.CarId == @params.CarId.Value)
    && (!@params.FileId.HasValue || data.FileId == @params.FileId.Value)
    && (!@params.Type.HasValue || data.Type == @params.Type.Value)
    && (!@params.CreatedAt.HasValue || data.CreatedAt > @params.CreatedAt.Value));