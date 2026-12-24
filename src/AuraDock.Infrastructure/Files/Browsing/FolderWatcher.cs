using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Infrastructure.Files.Browsing;

public sealed class FolderWatcher : IFolderWatcher
{
    private readonly List<FileSystemWatcher> watchers = [];

    public event Action? Changed;

    public void Watch(IReadOnlyList<string> folders)
    {
        Dispose();
        foreach (var folder in folders.Where(Directory.Exists))
        {
            var watcher = new FileSystemWatcher(folder);
            watcher.Created += OnChanged;
            watcher.Deleted += OnChanged;
            watcher.Changed += OnChanged;
            watcher.Renamed += OnChanged;
            watcher.EnableRaisingEvents = true;
            watchers.Add(watcher);
        }
    }

    public void Dispose()
    {
        foreach (var watcher in watchers) watcher.Dispose();
        watchers.Clear();
    }

    private void OnChanged(object sender, FileSystemEventArgs arguments) => Changed?.Invoke();
}
