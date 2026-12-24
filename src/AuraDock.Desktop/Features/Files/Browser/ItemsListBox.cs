using System.Windows.Controls;

namespace AuraDock.Desktop.Features.Files.Browser;

public sealed class ItemsListBox : ListBox
{
    // All at once, because one by one a large folder would take seconds.
    internal void SelectOnly(IEnumerable<FileItemViewModel> items) => SetSelectedItems(items);
}
