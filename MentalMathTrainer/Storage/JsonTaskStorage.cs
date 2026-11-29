using System.Text.Encodings.Web;
using System.Text.Json;
using MentalMathTrainer.Tasks;

namespace MentalMathTrainer.Storage;

public class JsonTaskStorage : ITaskStorage
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string path;

    public JsonTaskStorage(string path) => this.path = path;

    public string Path => path;

    public async Task<List<MathTask>> LoadAsync()
    {
        if (!File.Exists(path))
            return new List<MathTask>();

        string json;
        try
        {
            json = await File.ReadAllTextAsync(path);
        }
        catch (IOException ex)
        {
            throw new TaskStorageException($"Не вдалося прочитати файл {path}.", ex);
        }

        List<TaskRecord>? records;
        try
        {
            records = JsonSerializer.Deserialize<List<TaskRecord>>(json, Options);
        }
        catch (JsonException ex)
        {
            throw new TaskStorageException($"Файл {path} пошкоджено: це не коректний JSON.", ex);
        }

        var tasks = new List<MathTask>();
        foreach (var record in records ?? new List<TaskRecord>())
        {
            var task = TaskFactory.FromRecord(record);
            if (task is not null)
                tasks.Add(task);
        }

        return tasks;
    }

    public async Task SaveAsync(List<MathTask> tasks)
    {
        var records = new List<TaskRecord>();
        foreach (var task in tasks)
            records.Add(TaskFactory.ToRecord(task));

        var json = JsonSerializer.Serialize(records, Options);

        try
        {
            var folder = System.IO.Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);

            await File.WriteAllTextAsync(path, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new TaskStorageException($"Не вдалося записати файл {path}.", ex);
        }
    }
}