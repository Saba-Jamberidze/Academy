namespace Academy.Contracts;

/// <summary>An object that has a unique identifier (required by the repository).</summary>
internal interface IEntity
{
    /// <summary>Unique identifier of the entity.</summary>
    Guid Id { get; }
}
