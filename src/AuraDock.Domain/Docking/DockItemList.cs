namespace AuraDock.Domain.Docking;

public static class DockItemList
{
    // New items go before the separator that isolates the recycle bin.
    public static IReadOnlyList<DockItemDefinition> Insert(IReadOnlyList<DockItemDefinition> items, DockItemDefinition item)
    {
        var result = items.ToList();
        var bin = result.FindIndex(existing => existing.Kind == DockEntryKind.RecycleBin);
        var hasSeparator = bin > 0 && result[bin - 1].Kind == DockEntryKind.Separator;
        var isLast = item.Kind == DockEntryKind.RecycleBin || bin < 0;
        result.Insert(isLast ? result.Count : hasSeparator ? bin - 1 : bin, item);
        return result;
    }
}
