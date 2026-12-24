using AuraDock.Domain.Docking;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Launcher;
using AuraDock.UseCases.Windowing;

namespace AuraDock.UseCases.Docking;

public sealed class OpenDockEntry(IWindowCatalog windows, IAppLauncher launcher)
{
    public AppWindow? FindWindow(DockEntry entry) => windows.GetOpenWindows().FirstOrDefault(candidate =>
        entry.Kind == DockEntryKind.MinimizedWindow ? candidate.Handle == entry.Window : entry.BelongsTo(candidate.ProcessName));

    // From front to back.
    public IReadOnlyList<AppWindow> FindWindows(DockEntry entry) => windows.GetOpenWindows()
        .Where(window => !window.IsOverlay && entry.BelongsTo(window.ProcessName))
        .ToList();

    public void Activate(AppWindow window) => windows.Activate(window);

    public void OpenNew(DockEntry entry) => launcher.Launch(entry);
}
