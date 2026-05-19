using NetTopologySuite.Geometries;
using Shared.Abstraction;
using Shared.Enums;
using Shared.Results;

namespace CarService.Domain.Entities;

public class GeoZoneEntity : IEntity
{
    private GeoZoneEntity(Guid id, string name, GeoZoneTypeEnum type, Polygon area, bool isActive,
        DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        Type = type;
        Area = area;
        IsActive = isActive;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public GeoZoneTypeEnum Type { get; private set; }
    public Polygon Area { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Result<GeoZoneEntity> Create(
        string name, GeoZoneTypeEnum type, Polygon area, bool isActive
    )
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add("name must not be empty.");
        }

        if (area.IsEmpty)
        {
            errors.Add("area must not be empty.");
        }

        if (errors.Count > 0)
        {
            return Result<GeoZoneEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        var category = new GeoZoneEntity(
            Guid.NewGuid(),
            name,
            type,
            area,
            isActive,
            DateTimeOffset.UtcNow);

        return Result<GeoZoneEntity>.Success(category);
    }

    public Result UpdateDetails(string name, GeoZoneTypeEnum type, Polygon area)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add("name must not be empty.");
        }

        if (area.IsEmpty)
        {
            errors.Add("area must not be empty.");
        }

        if (errors.Count > 0)
        {
            return Result<GeoZoneEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        Name = name;
        Type = type;
        Area = area;

        return Result.Success();
    }
    
    public Result UpdateArea(Polygon area)
    {
        if (area.IsEmpty)
        {
            return Result.Failure(
                        Error.Validation(
                            "Command.Invalid",
                            "area must not be empty"));
        }
        
        Area = area;

        return Result.Success();
    }
    
    public void Activate()
    {
        if (IsActive)
        {
            return;
        }

        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;
    }
}