namespace University_project.Contracts;

/// <summary>მონაცემთა სიის ფაილში შენახვისა და წაკითხვის კონტრაქტი.</summary>
internal interface IFileService<T>
{
    void SaveChanges(List<T> data);
    List<T> GetListFromFile();
}
