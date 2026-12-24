using AuraDock.Domain.Docking;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Launcher;
using AuraDock.UseCases.Windowing;

namespace AuraDock.UseCases.Shell;

public sealed class GetShellSnapshot(IWindowCatalog windows, IAppTitleResolver titles)
{
    private const string FallbackTitle = "Windows";

    public ShellSnapshot Execute(IReadOnlyList<DockEntry> entries)
    {
        var active = windows.GetActiveWindow();
        var open = windows.GetOpenWindows();
        var processes = open
            .Select(window => window.ProcessName)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return new ShellSnapshot(GetTitle(active, entries), active?.IsFullscreen ?? false, open.FirstOrDefault(window => window.Handle == active?.Handle), open, processes);
    }

    private string GetTitle(AppWindow? active, IReadOnlyList<DockEntry> entries)
    {
        if (active is null || active.ProcessPath.Length == 0) return FallbackTitle;
        var pinned = entries.FirstOrDefault(entry => entry.BelongsTo(active.ProcessName));
        return pinned?.Name ?? AppNaming.GetName(active, titles);
    }
}
