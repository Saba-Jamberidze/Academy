using University_project.Contracts;

namespace University_project.Repositories;

/// <summary>
/// ზოგადი რეპოზიტორია: ინახავს სიას მეხსიერებაში და ყოველი ცვლილების შემდეგ წერს ფაილში.
/// ფაილთან მუშაობა IFileService-ს ეკისრება (dependency inversion).
/// </summary>
internal class Repository<T> : IRepository<T> where T : IEntity
{
    private readonly List<T> items;
    private readonly IFileService<T> fileService;

    public Repository(IFileService<T> fileService)
    {
        this.fileService = fileService;
        items = fileService.GetListFromFile();
    }

    public IReadOnlyList<T> GetAll() => items.AsReadOnly();

    public T? GetById(Guid id) => items.FirstOrDefault(i => i.Id == id);

    public void Add(T item)
    {
        items.Add(item);
        fileService.SaveChanges(items);
    }

    public bool Delete(Guid id)
    {
        T? item = GetById(id);
        if (item is null)
        {
            return false;
        }

        items.Remove(item);
        fileService.SaveChanges(items);
        return true;
    }

    public void SaveChanges() => fileService.SaveChanges(items);
}