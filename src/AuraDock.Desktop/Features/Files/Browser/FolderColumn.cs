using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using AuraDock.Domain.Files.Places;

namespace AuraDock.Desktop.Features.Files.Browser;

// One folder of the view in columns.
internal sealed class FolderColumn : Border
{
    public const double ColumnWidth = 230;

    private bool isUpdating;
    private string? opened;

    public FolderColumn(FolderList folder, DataTemplate item, Style container, GroupStyle groups)
    {
        Folder = folder;
        Items = new ItemsListBox
        {
            SelectionMode = SelectionMode.Extended,
            AllowDrop = true,
            IsSynchronizedWithCurrentItem = false,
            ItemsSource = folder.View,
            ItemTemplate = item,
            ItemContainerStyle = container,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            Background = System.Windows.Media.Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(6)
        };
        Items.GroupStyle.Add(groups);
        ScrollViewer.SetHorizontalScrollBarVisibility(Items, ScrollBarVisibility.Disabled);
        VirtualizingPanel.SetIsVirtualizingWhenGrouping(Items, true);
        Items.SelectionChanged += OnSelectionChanged;
        folder.Items.CollectionChanged += OnItemsChanged;
        // Showing an item of this column does not move the other ones.
        RequestBringIntoView += (_, arguments) => arguments.Handled = true;
        Child = Items;
        Width = ColumnWidth;
        BorderThickness = new Thickness(0, 0, 1, 0);
        SetResourceReference(BorderBrushProperty, "Divider");
    }

    // The person selected something else.
    public event Action? Selected;
    // What was selected is no longer in the folder.
    public event Action? Lost;

    public FolderList Folder { get; }
    public ItemsListBox Items { get; }

    // The folder of the next column stays selected in this one.
    public void ShowOpened(string? path)
    {
        var previous = opened;
        opened = path;
        if (path is not null) SelectOpened();
        else if (previous is not null && ItemSelection.Get(Items) is [{ } only] && LocationPath.Same(only.Item.FullPath, previous)) Update(Items.UnselectAll);
    }

    public void Unselect() => Update(Items.UnselectAll);

    public void SelectFirst()
    {
        if (Items.SelectedItem is null && Items.Items.Count > 0) Items.SelectedIndex = 0;
    }

    // The arrows begin at the item that has the focus, and not at the selected one.
    public void FocusSelected()
    {
        if (Items.SelectedItem is { } item)
        {
            Items.ScrollIntoView(item);
            Items.UpdateLayout();
            if (Items.ItemContainerGenerator.ContainerFromItem(item) is ListBoxItem container && container.Focus()) return;
        }
        Items.Focus();
    }

    public void Close() => Folder.Items.CollectionChanged -= OnItemsChanged;

    private void SelectOpened()
    {
        if (Items.SelectedItems.Count == 1 && IsOpened((FileItemViewModel)Items.SelectedItem)) return;
        if (Folder.Items.FirstOrDefault(IsOpened) is not { } item) return;
        Update(() => Items.SelectedItem = item);
        Items.ScrollIntoView(item);
    }

    private bool IsOpened(FileItemViewModel item) => opened is not null && LocationPath.Same(item.Item.FullPath, opened);

    // Reading the folder again puts the items back one by one.
    private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs arguments)
    {
        if (arguments.NewItems is [FileItemViewModel item] && IsOpened(item)) Dispatcher.BeginInvoke(SelectOpened);
    }

    private void Update(Action change)
    {
        isUpdating = true;
        change();
        isUpdating = false;
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs arguments)
    {
        if (isUpdating) return;
        if (arguments.AddedItems.Count == 0 && !arguments.RemovedItems.Cast<FileItemViewModel>().All(Folder.Items.Contains)) Lost?.Invoke();
        else Selected?.Invoke();
    }
}
