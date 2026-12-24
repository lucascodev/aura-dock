using System.Windows.Threading;
using AuraDock.Domain.Files;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Desktop.Features.Files.Browser;

// The zoom of one window, the same in all of its tabs.
internal sealed class FilesZoom
{
    private static readonly TimeSpan SaveDelay = TimeSpan.FromMilliseconds(600);

    private readonly IFolderViewRepository repository;
    private readonly DispatcherTimer saving;

    public FilesZoom(IFolderViewRepository repository)
    {
        this.repository = repository;
        Value = repository.Load().Zoom;
        // The wheel goes through many levels, and only the last one is worth writing to the disk.
        saving = new DispatcherTimer { Interval = SaveDelay };
        saving.Tick += (_, _) => SaveNow();
    }

    public event Action? Changed;

    public double Value { get; private set; }

    public void Increase() => Set(FolderZoom.GetNext(Value));

    public void Decrease() => Set(FolderZoom.GetPrevious(Value));

    public void Reset() => Set(FolderZoom.Normal);

    public void SaveNow()
    {
        if (!saving.IsEnabled) return;
        saving.Stop();
        repository.Save(repository.Load() with { Zoom = Value });
    }

    private void Set(double value)
    {
        if (value == Value) return;
        Value = value;
        saving.Stop();
        saving.Start();
        Changed?.Invoke();
    }
}
