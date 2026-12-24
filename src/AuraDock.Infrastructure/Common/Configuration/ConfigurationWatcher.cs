using AuraDock.UseCases.Theming;

namespace AuraDock.Infrastructure.Common.Configuration;

public sealed class ConfigurationWatcher : IConfigurationWatcher
{
    private readonly FileSystemWatcher watcher;

    public ConfigurationWatcher(ConfigurationFolder folder)
    {
        watcher = new FileSystemWatcher(folder.FullPath, "*.json");
        watcher.Changed += OnFileChanged;
        watcher.Created += OnFileChanged;
        watcher.Renamed += OnFileChanged;
        watcher.EnableRaisingEvents = true;
    }

    public event Action? Changed;

    public void Dispose() => watcher.Dispose();

    private void OnFileChanged(object sender, FileSystemEventArgs arguments) => Changed?.Invoke();
}
