using System.Text.Json;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.Terminal.Commands;

namespace AuraDock.Infrastructure.Terminal;

public sealed class JsonCommandHistoryStore(ConfigurationFolder folder) : ICommandHistoryStore
{
    private const int MaximumImported = 2000;
    private readonly Lock saveLock = new();
    private int lastRequest;

    public IReadOnlyList<HistoryEntry> Load()
    {
        try
        {
            if (!File.Exists(folder.TerminalHistoryFile)) return Import();
            var saved = JsonSerializer.Deserialize<List<HistoryEntry>>(File.ReadAllText(folder.TerminalHistoryFile), JsonConfiguration.Options) ?? [];
            // The rules about secrets can become stricter in a new version.
            return saved.Where(entry => !SecretDetector.HasSecret(entry.Text)).ToList();
        }
        catch (Exception exception) when (exception is JsonException or IOException)
        {
            folder.Log($"terminal-history.json ignorado: {exception.Message}");
            return [];
        }
    }

    // Written away from the interface, and only the newest of several requests in a row.
    public void Save(IReadOnlyList<HistoryEntry> entries)
    {
        var copy = entries.ToList();
        var request = Interlocked.Increment(ref lastRequest);
        Task.Run(() =>
        {
            lock (saveLock)
            {
                if (request != lastRequest) return;
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(folder.TerminalHistoryFile)!);
                    File.WriteAllText(folder.TerminalHistoryFile, JsonSerializer.Serialize(copy, JsonConfiguration.Options));
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    folder.Log($"terminal-history.json não foi salvo: {exception.Message}");
                }
            }
        });
    }

    // The first time, the suggestions start with what was already used in PowerShell and Git Bash.
    private static List<HistoryEntry> Import()
    {
        string[] files =
        [
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".bash_history"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\PowerShell\PSReadLine\ConsoleHost_history.txt")
        ];
        return files
            .Where(File.Exists)
            .SelectMany(ReadLines)
            // Lines that end with ` or \ are pieces of a longer command.
            .Where(line => line.Length > 2 && line[0] != '#' && line[^1] is not ('`' or '\\') && !SecretDetector.HasSecret(line))
            .Reverse()
            .Distinct()
            .Take(MaximumImported)
            .Reverse()
            .Select(line => new HistoryEntry(line, "", DateTime.UnixEpoch))
            .ToList();
    }

    private static string[] ReadLines(string path)
    {
        try
        {
            return File.ReadAllLines(path).Select(line => line.Trim()).ToArray();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }
}
