using CarService.Domain.Entities;
using CarService.Domain.SpecificationParams;
using Shared.Abstraction;

namespace CarService.Domain.Specification;

public class CarLocationSnapshotFilterSpecification(CarLocationSnapshotFilterParams @params) : BaseSpecification<CarLocationSnapshotEntity>(data =>
    (!@params.CarId.HasValue || data.CarId == @params.CarId.Value)
    && (!@params.RecordedAt.HasValue || data.RecordedAt > @params.RecordedAt.Value)
    && (!@params.ReceivedAt.HasValue || data.ReceivedAt > @params.ReceivedAt.Value));