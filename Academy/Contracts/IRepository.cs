namespace Academy.Contracts;

/// <summary>Contract for accessing stored entities. Reads are in-memory; writes persist to the file asynchronously.</summary>
internal interface IRepository<T> where T : IEntity
{
    /// <summary>Returns all items (served from memory).</summary>
    IReadOnlyList<T> GetAll();

    /// <summary>Finds an item by its Id, or returns null if it does not exist.</summary>
    /// <param name="id">The Id of the item.</param>
    T? GetById(Guid id);

    /// <summary>Adds an item and asynchronously saves the list to the file.</summary>
    /// <param name="item">The item to add.</param>
    Task AddAsync(T item);

    /// <summary>Deletes an item by Id and asynchronously saves the list to the file.</summary>
    /// <param name="id">The Id of the item to delete.</param>
    /// <returns>True if the item was found and deleted; otherwise false.</returns>
    Task<bool> DeleteAsync(Guid id);

    /// <summary>Asynchronously saves the current list to the file (used when an item was changed in place).</summary>
    Task SaveChangesAsync();
}
