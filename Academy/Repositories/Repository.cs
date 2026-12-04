using Academy.Contracts;

namespace Academy.Repositories;

/// <summary>
/// Generic repository: keeps the list in memory and asynchronously writes it to the file after every change.
/// File access is delegated to <see cref="IFileService{T}"/> (dependency inversion).
/// Create instances with <see cref="CreateAsync"/>, because loading the file is asynchronous and a constructor cannot be awaited.
/// </summary>
internal class Repository<T> : IRepository<T> where T : IEntity
{
    private readonly List<T> items;
    private readonly IFileService<T> fileService;

    /// <summary>Private so that the repository is always created together with its loaded data.</summary>
    private Repository(IFileService<T> fileService, List<T> items)
    {
        this.fileService = fileService;
        this.items = items;
    }

    /// <summary>Asynchronously loads the data from the file and creates the repository.</summary>
    /// <param name="fileService">The service that reads and writes the file.</param>
    public static async Task<Repository<T>> CreateAsync(IFileService<T> fileService)
    {
        List<T> items = await fileService.GetListFromFileAsync();
        return new Repository<T>(fileService, items);
    }

    /// <inheritdoc />
    public IReadOnlyList<T> GetAll() => items.AsReadOnly();

    /// <inheritdoc />
    public T? GetById(Guid id) => items.FirstOrDefault(i => i.Id == id);

    /// <inheritdoc />
    public async Task AddAsync(T item)
    {
        items.Add(item);
        await fileService.SaveChangesAsync(items);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(Guid id)
    {
        T? item = GetById(id);
        if (item is null)
        {
            return false;
        }

        items.Remove(item);
        await fileService.SaveChangesAsync(items);
        return true;
    }

    /// <inheritdoc />
    public Task SaveChangesAsync() => fileService.SaveChangesAsync(items);
}
