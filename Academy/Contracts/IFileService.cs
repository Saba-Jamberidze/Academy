namespace Academy.Contracts;

/// <summary>Contract for asynchronously saving a list of data to a file and reading it back.</summary>
internal interface IFileService<T>
{
    /// <summary>Asynchronously writes the whole list to the file.</summary>
    /// <param name="data">The list to store.</param>
    Task SaveChangesAsync(List<T> data);

    /// <summary>Asynchronously reads the list from the file.</summary>
    /// <returns>The stored list, or an empty list if the file is missing or empty.</returns>
    Task<List<T>> GetListFromFileAsync();
}
