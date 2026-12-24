using AuraDock.Domain.Docking;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Launcher;
using AuraDock.UseCases.Shell;

namespace AuraDock.UseCases.Docking;

// Open apps in the order they were opened, for the dock to show beside the pinned ones.
public sealed class RunningApps(IAppTitleResolver titles, TimeProvider clock)
{
    // Splash screens and other windows that last an instant must not make the dock jump.
    private static readonly TimeSpan SettleTime = TimeSpan.FromMilliseconds(300);

    private const string OwnProcessName = "AuraDock";

    private readonly List<(DockEntry Entry, DateTimeOffset SeenAt)> seen = [];

    public IReadOnlyList<DockEntry> Entries { get; private set; } = [];

    // Returns whether the list changed.
    public bool Update(IReadOnlyList<AppWindow> windows)
    {
        var now = clock.GetUtcNow();
        var apps = windows.Where(IsApp).DistinctBy(window => window.ProcessName, StringComparer.OrdinalIgnoreCase).ToList();
        seen.RemoveAll(item => !apps.Any(app => item.Entry.BelongsTo(app.ProcessName)));
        foreach (var app in apps.Where(app => !seen.Any(item => item.Entry.BelongsTo(app.ProcessName)))) seen.Add((CreateEntry(app), now));

        var settled = seen.Where(item => now - item.SeenAt >= SettleTime).Select(item => item.Entry).ToList();
        if (settled.SequenceEqual(Entries)) return false;
        Entries = settled;
        return true;
    }

    private static bool IsApp(AppWindow window) =>
        AppFilter.IsApp(window) && !window.ProcessName.Equals(OwnProcessName, StringComparison.OrdinalIgnoreCase);

    private DockEntry CreateEntry(AppWindow window) =>
        new(DockEntryKind.App, AppNaming.GetName(window, titles), window.ProcessName, window.ProcessPath, window.IsStoreApp);
}
