using System.Collections.Concurrent;
using System.Diagnostics;
using AuraDock.UseCases.Launcher;

namespace AuraDock.Infrastructure.Launcher;

public sealed class AppTitleResolver : IAppTitleResolver
{
    private readonly ConcurrentDictionary<string, string> titles = new();

    public string Resolve(string processPath)
    {
        if (titles.TryGetValue(processPath, out var known)) return known;
        var description = File.Exists(processPath) ? FileVersionInfo.GetVersionInfo(processPath).FileDescription : null;
        var title = string.IsNullOrWhiteSpace(description) ? Path.GetFileNameWithoutExtension(processPath) : description;
        return titles[processPath] = title;
    }
}
