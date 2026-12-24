namespace AuraDock.Domain.Docking;

public static class DockEntryList
{
    // Pinned apps, then open apps that are not pinned, then minimized windows beside the recycle bin.
    public static IReadOnlyList<DockEntry> Compose(IReadOnlyList<DockEntry> pinned, IReadOnlyList<DockEntry> running, IReadOnlyList<DockEntry> minimized)
    {
        var unpinned = running.Where(app => !pinned.Any(entry => entry.BelongsTo(app.ProcessName))).ToList();
        if (unpinned.Count == 0 && minimized.Count == 0) return pinned;

        var bin = pinned.ToList().FindIndex(entry => entry.Kind == DockEntryKind.RecycleBin);
        var end = bin < 0 ? pinned.Count : bin;
        while (end > 0 && pinned[end - 1].IsSeparator) end--;

        var result = pinned.Take(end).ToList();
        AddGroup(result, unpinned);
        AddGroup(result, [.. minimized, .. bin < 0 ? [] : pinned.Skip(bin)]);
        return result;
    }

    public static IReadOnlyList<DockEntry> MoveLauncherToEnd(IReadOnlyList<DockEntry> entries) =>
        [.. entries.Where(entry => entry.Kind != DockEntryKind.StartMenu), .. entries.Where(entry => entry.Kind == DockEntryKind.StartMenu)];

    public static IReadOnlyList<DockEntry> MoveLauncherToStart(IReadOnlyList<DockEntry> entries) =>
        [.. entries.Where(entry => entry.Kind == DockEntryKind.StartMenu), .. entries.Where(entry => entry.Kind != DockEntryKind.StartMenu)];

    // The apps are counted from one, without the menu, the trash and the minimized windows.
    public static DockEntry? FindApp(IReadOnlyList<DockEntry> entries, int position) => entries
        .Where(entry => entry.Kind is DockEntryKind.App or DockEntryKind.Files or DockEntryKind.Settings or DockEntryKind.Terminal)
        .ElementAtOrDefault(position - 1);

    private static void AddGroup(List<DockEntry> result, IReadOnlyList<DockEntry> group)
    {
        if (group.Count == 0) return;
        if (result.Count > 0) result.Add(new DockEntry(DockEntryKind.Separator));
        result.AddRange(group);
    }
}
