using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Academy.Contracts;

namespace Academy.Services;

/// <summary>Asynchronously saves and reads lists in a JSON file (inside the Data folder).</summary>
internal class JsonFileService<T> : IFileService<T>
{
    private const string FolderName = "Data";
    private readonly string filePath;

    /// <summary>
    /// Allows only one read/write of this file at a time.
    /// A <see cref="SemaphoreSlim"/> is used instead of <c>lock</c> because <c>await</c> is not allowed inside a lock block.
    /// </summary>
    private readonly SemaphoreSlim fileLock = new(1, 1);

    private readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // keeps Georgian letters readable in the file
        Converters = { new JsonStringEnumConverter() }          // enums are stored as text (Lesson, Assignment...)
    };

    /// <summary>Creates the service for the given file name inside the Data folder.</summary>
    /// <param name="fileName">Name of the JSON file, e.g. "students.json".</param>
    public JsonFileService(string fileName)
    {
        filePath = GetFilePath(fileName);
    }

    /// <summary>
    /// The Data folder is located in the project folder (three levels above bin/Debug/net10.0).
    /// <see cref="AppContext.BaseDirectory"/> is used instead of the working directory, because the working
    /// directory differs depending on how the program is started (Visual Studio, dotnet run).
    /// </summary>
    private static string GetFilePath(string fileName)
    {
        string folderPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", FolderName));
        Directory.CreateDirectory(folderPath);
        return Path.Combine(folderPath, fileName);
    }

    /// <summary>Asynchronously writes the whole list to the file.</summary>
    public async Task SaveChangesAsync(List<T> data)
    {
        await fileLock.WaitAsync();
        try
        {
            string json = JsonSerializer.Serialize(data, options);
            await using StreamWriter writer = new StreamWriter(filePath);
            await writer.WriteAsync(json);
        }
        finally
        {
            fileLock.Release();
        }
    }

    /// <summary>
    /// Asynchronously reads the list from the file. If the file does not exist or is empty,
    /// creates it and returns an empty list.
    /// </summary>
    public async Task<List<T>> GetListFromFileAsync()
    {
        await fileLock.WaitAsync();
        try
        {
            if (File.Exists(filePath))
            {
                using StreamReader reader = new StreamReader(filePath);
                string json = await reader.ReadToEndAsync();
                if (!string.IsNullOrWhiteSpace(json))
                {
                    return JsonSerializer.Deserialize<List<T>>(json, options) ?? new List<T>();
                }
            }
        }
        finally
        {
            fileLock.Release();
        }

        // Called after the lock is released, because SemaphoreSlim is not re-entrant.
        await SaveChangesAsync(new List<T>());
        return new List<T>();
    }
}
