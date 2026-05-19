using Shared.Abstraction;
using Shared.Results;

namespace CarService.Domain.Entities;

public class CategoryEntity : IEntity
{
    private CategoryEntity(Guid id, string name, string? description, int sortOrder, bool isActive, DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        Description = description;
        SortOrder = sortOrder;
        IsActive = isActive;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Result<CategoryEntity> Create(
        string name, string? description, int sortOrder, bool isActive
    )
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add("name must not be empty.");
        }

        if (sortOrder < 0)
        {
            errors.Add("sortOrder must be greater than 0.");
        }

        if (errors.Count > 0)
        {
            return Result<CategoryEntity>.Failure(
                Error.Validation(
                    "Command.Invalid",
                    string.Join("; ", errors)));
        }

        var category = new CategoryEntity(
            Guid.NewGuid(),
            name, 
            description, 
            sortOrder, 
            isActive,
            DateTimeOffset.Now);

        return Result<CategoryEntity>.Success(category);
    }
    
    public Result UpdateInfo(string name, string? description, int sortOrder)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "name must not be empty"));
        }
        
        if (sortOrder < 0)
        {
            return Result.Failure(
                Error.Validation(
                    "Command.Invalid",
                    "sortOrder must be greater than 0."));
        }

        Name = name;
        Description = description;
        SortOrder = sortOrder;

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
