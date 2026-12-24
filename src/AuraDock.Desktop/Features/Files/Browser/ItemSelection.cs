using System.Windows.Controls;

namespace AuraDock.Desktop.Features.Files.Browser;

internal static class ItemSelection
{
    // In the order of the screen, and not in the one of the clicks, because renaming numbers the items.
    public static IReadOnlyList<FileItemViewModel> Get(ListBox list)
    {
        if (list.SelectedItems.Count == 0) return [];
        var selected = list.SelectedItems.Cast<FileItemViewModel>().ToHashSet();
        return list.Items.Cast<FileItemViewModel>().Where(selected.Contains).ToList();
    }

    public static void Invert(ListBox list)
    {
        var selected = Get(list).ToHashSet();
        list.UnselectAll();
        foreach (var item in list.Items.Cast<FileItemViewModel>().Where(item => !selected.Contains(item)).ToList()) list.SelectedItems.Add(item);
    }
}
