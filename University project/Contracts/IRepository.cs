namespace University_project.Contracts;

/// <summary>მონაცემებთან წვდომის კონტრაქტი.</summary>
internal interface IRepository<T> where T : IEntity
{
    IReadOnlyList<T> GetAll();
    T? GetById(Guid id);
    void Add(T item);
    bool Delete(Guid id);

    /// <summary>ინახავს ცვლილებებს ფაილში (როცა ობიექტი ადგილზე შეიცვალა).</summary>
    void SaveChanges();
}