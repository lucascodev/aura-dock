using AuraDock.Domain.Docking;
using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Docking;

// Minimized windows in the order they were minimized. Without a picture one would look like the icon of its app repeated, so it stays out.
public sealed class MinimizedWindows(TimeProvider clock, Predicate<nint> hasPicture)
{
    private static readonly TimeSpan ReservationTime = TimeSpan.FromSeconds(1);

    private readonly List<DockEntry> entries = [];
    private readonly Dictionary<nint, DateTimeOffset> reservations = [];

    public IReadOnlyList<DockEntry> Entries => entries;

    // The place in the dock has to exist before the window is minimized, so the animation can fly to it.
    public bool Reserve(AppWindow window)
    {
        if (!AppFilter.IsApp(window) || Contains(window.Handle)) return false;
        reservations[window.Handle] = clock.GetUtcNow();
        entries.Add(CreateEntry(window));
        return true;
    }

    // Returns whether the list changed.
    public bool Update(IReadOnlyList<AppWindow> windows)
    {
        var minimized = windows.Where(window => window.IsMinimized && AppFilter.IsApp(window) && hasPicture(window.Handle)).ToList();
        foreach (var window in windows.Where(window => window.IsMinimized)) reservations.Remove(window.Handle);
        foreach (var expired in reservations.Where(item => clock.GetUtcNow() - item.Value >= ReservationTime).Select(item => item.Key).ToList()) reservations.Remove(expired);

        var removed = entries.RemoveAll(entry => !reservations.ContainsKey(entry.Window) && !minimized.Any(window => window.Handle == entry.Window));
        var added = minimized.Where(window => !Contains(window.Handle)).Select(CreateEntry).ToList();
        entries.AddRange(added);
        return removed > 0 || added.Count > 0;
    }

    private bool Contains(nint handle) => entries.Any(entry => entry.Window == handle);

    private static DockEntry CreateEntry(AppWindow window) =>
        new(DockEntryKind.MinimizedWindow, window.Title, "", window.ProcessPath, window.IsStoreApp) { Window = window.Handle };
}
