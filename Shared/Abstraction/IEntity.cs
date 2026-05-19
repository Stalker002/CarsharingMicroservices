namespace Shared.Abstraction;

public interface IEntity
{
    Guid Id { get; }
    DateTimeOffset CreatedAt { get; }
}