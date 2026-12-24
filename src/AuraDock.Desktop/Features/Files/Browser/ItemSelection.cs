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

    public static void Invert(ItemsListBox list)
    {
        var selected = Get(list).ToHashSet();
        Set(list, item => !selected.Contains(item));
    }

    public static void Set(ItemsListBox list, Func<FileItemViewModel, bool> isWanted) =>
        list.SelectOnly(list.Items.Cast<FileItemViewModel>().Where(isWanted).ToList());
}
