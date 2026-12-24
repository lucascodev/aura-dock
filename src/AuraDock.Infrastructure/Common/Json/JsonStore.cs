using System.Text.Json;
using AuraDock.Infrastructure.Common.Configuration;

namespace AuraDock.Infrastructure.Common.Json;

// One file of the configuration folder. A broken file never stops the app: it goes to the log and the caller uses its default.
internal sealed class JsonStore(ConfigurationFolder folder, string path)
{
    private readonly string name = Path.GetFileName(path);

    // For files with something that the person wrote and could not be made again.
    public bool KeepsCopy { get; init; }

    public bool Exists => File.Exists(path);

    public T? Read<T>() where T : class
    {
        try
        {
            return Exists ? JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonConfiguration.Options) : null;
        }
        catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
        {
            if (KeepsCopy) Copy();
            folder.Log($"{name} ignored: {exception.Message}");
            return null;
        }
    }

    public void Write<T>(T value, JsonSerializerOptions? options = null)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var content = JsonSerializer.Serialize(value, options ?? JsonConfiguration.Options);
            if (KeepsCopy) Replace(content);
            else File.WriteAllText(path, content);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            folder.Log($"{name} was not saved: {exception.Message}");
        }
    }

    // A power cut in the middle leaves the old file whole.
    private void Replace(string content)
    {
        var temporary = path + ".tmp";
        File.WriteAllText(temporary, content);
        File.Move(temporary, path, true);
    }

    private void Copy()
    {
        try
        {
            File.Copy(path, path + ".bak", true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            folder.Log($"{name} without a copy: {exception.Message}");
        }
    }
}
