using AuraDock.Domain.Theming.Docking;

namespace AuraDock.Domain.Docking;

// Every center is measured from the middle of the dock window.
public static class DockLayout
{
    public const double SeparatorLength = 17;

    public static IReadOnlyList<double> GetRestingCenters(IReadOnlyList<DockEntry> entries, DockTheme theme) =>
        GetCenters(entries, theme, -GetLength(entries, theme) / 2);

    // The items start at the top, and the button that opens every app stays alone at the other end.
    public static IReadOnlyList<double> GetWholeSideCenters(IReadOnlyList<DockEntry> entries, DockTheme theme, double length, double padding)
    {
        var (items, launcher) = SplitLauncher(entries);
        var centers = GetCenters(items, theme, (-length / 2) + padding);
        return launcher is null ? centers : [.. centers, (length / 2) - padding - (GetSlot(theme) / 2)];
    }

    // In a panel from side to side, everything starts at the left.
    public static IReadOnlyList<double> GetPanelCenters(IReadOnlyList<DockEntry> entries, DockTheme theme, double length, double padding) =>
        GetCenters(entries, theme, (-length / 2) + padding);

    public static (IReadOnlyList<DockEntry> Items, DockEntry? Launcher) SplitLauncher(IReadOnlyList<DockEntry> entries) =>
        entries.Count > 0 && entries[^1].Kind == DockEntryKind.StartMenu ? (entries.Take(entries.Count - 1).ToList(), entries[^1]) : (entries, null);

    private static List<double> GetCenters(IReadOnlyList<DockEntry> entries, DockTheme theme, double position)
    {
        var slot = GetSlot(theme);
        var centers = new List<double>();
        foreach (var entry in entries)
        {
            if (!entry.IsSeparator) centers.Add(position + (slot / 2));
            position += entry.IsSeparator ? SeparatorLength : slot;
        }
        return centers;
    }

    private static double GetLength(IReadOnlyList<DockEntry> entries, DockTheme theme) => entries.Sum(entry => entry.IsSeparator ? SeparatorLength : GetSlot(theme));

    private static double GetSlot(DockTheme theme) => theme.IconSize + (2 * theme.IconSpacing);
}
