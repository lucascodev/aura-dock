using AuraDock.Domain.Docking;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Launcher;
using AuraDock.UseCases.Shell;
using AuraDock.UseCases.Windowing;

namespace AuraDock.UseCases.Docking;

public sealed class OpenDockEntry(IWindowCatalog windows, IAppLauncher launcher, IShellPanels panels)
{
    public AppWindow? FindWindow(DockEntry entry) => windows.GetOpenWindows().FirstOrDefault(candidate =>
        entry.Kind == DockEntryKind.MinimizedWindow ? candidate.Handle == entry.Window : entry.BelongsTo(candidate.ProcessName));

    // From front to back.
    public IReadOnlyList<AppWindow> FindWindows(DockEntry entry) => windows.GetOpenWindows()
        .Where(window => !window.IsOverlay && entry.BelongsTo(window.ProcessName))
        .ToList();

    public void Activate(AppWindow window) => windows.Activate(window);

    public OpenOutcome Execute(DockEntry entry)
    {
        if (entry.Kind == DockEntryKind.StartMenu)
        {
            panels.OpenStartMenu();
            return OpenOutcome.OpenedPanel;
        }

        var window = FindWindow(entry);
        if (window is not null) windows.Activate(window);
        // A window that closed in the meantime must not start its app again.
        if (window is not null || entry.Kind == DockEntryKind.MinimizedWindow) return OpenOutcome.ActivatedWindow;

        launcher.Launch(entry);
        return OpenOutcome.Launched;
    }
}
