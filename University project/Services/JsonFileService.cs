using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using University_project.Contracts;

namespace University_project.Services;

/// <summary>სიების შენახვა/წაკითხვა JSON ფაილში (Data საქაღალდეში).</summary>
internal class JsonFileService<T> : IFileService<T>
{
    private const string FolderName = "Data";
    private readonly string filePath;

    private readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // ქართული ასოები წასაკითხად
        Converters = { new JsonStringEnumConverter() }          // enum-ები ტექსტად (Lesson, Assignment...)
    };

    public JsonFileService(string fileName)
    {
        filePath = GetFilePath(fileName);
    }

    /// <summary>Data საქაღალდე პროექტის საქაღალდეშია (bin/Debug/net10.0-დან სამი დონით ზევით).</summary>
    private static string GetFilePath(string fileName)
    {
        string workingDirectory = Environment.CurrentDirectory;
        string projectDirectory = Directory.GetParent(workingDirectory)?.Parent?.Parent?.FullName ?? string.Empty;
        string folderPath = Path.Combine(projectDirectory, FolderName);
        Directory.CreateDirectory(folderPath);
        return Path.Combine(folderPath, fileName);
    }

    /// <summary>წერს მთელ სიას ფაილში.</summary>
    public void SaveChanges(List<T> data)
    {
        string json = JsonSerializer.Serialize(data, options);
        File.WriteAllText(filePath, json);
    }

    /// <summary>
    /// კითხულობს სიას ფაილიდან. თუ ფაილი არ არსებობს ან ცარიელია, ქმნის/აბრუნებს ცარიელ სიას.
    /// </summary>
    public List<T> GetListFromFile()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            if (!string.IsNullOrWhiteSpace(json))
            {
                return JsonSerializer.Deserialize<List<T>>(json, options) ?? new List<T>();
            }
        }

        SaveChanges(new List<T>());
        return new List<T>();
    }
}