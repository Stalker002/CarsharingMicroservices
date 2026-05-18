using CarService.Domain.Entities;
using CarService.Domain.SpecificationParams;
using Shared.Abstraction;

namespace CarService.Domain.Specification;

public class FuelLevelSnapshotFilterSpecification(FuelLevelSnapshotFilterParams @params) : BaseSpecification<FuelLevelSnapshotEntity>(data =>
    (!@params.CarId.HasValue || data.CarId == @params.CarId.Value)
    && (!@params.RecordedAt.HasValue || data.RecordedAt > @params.RecordedAt.Value));