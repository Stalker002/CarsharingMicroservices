using CarService.Domain.Entities;
using CarService.Domain.SpecificationParams;
using Shared.Abstraction;

namespace CarService.Domain.Specification;

public class GeoZoneFilterSpecification(GeoZoneFilterParams @params) : BaseSpecification<GeoZoneEntity>(data =>
    (!@params.Type.HasValue || data.Type == @params.Type.Value)
    && (!@params.CreatedAt.HasValue || data.CreatedAt > @params.CreatedAt.Value));