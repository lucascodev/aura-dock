using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AuraDock.Desktop.Features.Files.Selection;

namespace AuraDock.Desktop.Features.Files.Browser;

// Opening, dragging and dropping in a list of files.
internal sealed class ItemsMouse
{
    private readonly ItemsListBox list;
    private readonly FilesViewModel viewModel;
    private readonly FilesCommands commands;
    private readonly Func<string> getFolder;
    private Point? pressedAt;
    private FileItemViewModel? pressedAmongOthers;

    public ItemsMouse(ItemsListBox list, FilesViewModel viewModel, FilesCommands commands, Func<string> getFolder)
    {
        this.list = list;
        this.viewModel = viewModel;
        this.commands = commands;
        this.getFolder = getFolder;
        list.MouseRightButtonUp += OnRightClicked;
        list.PreviewMouseDown += OnPressed;
        list.PreviewMouseLeftButtonUp += (_, _) => OnReleased();
        list.PreviewMouseMove += OnMouseMove;
        list.Drop += OnDropped;
    }

    // With what is selected, or nothing for the folder itself.
    public event Action<IReadOnlyList<FileItemViewModel>, MouseEventArgs>? MenuRequested;

    public static FileItemViewModel? FindItem(object source) => (source as FrameworkElement)?.DataContext as FileItemViewModel;

    private void OnPressed(object sender, MouseButtonEventArgs arguments)
    {
        var item = FindItem(arguments.OriginalSource);
        if (arguments.ChangedButton == MouseButton.Left) OnLeftPressed(item, arguments);
        if (arguments.ChangedButton != MouseButton.Middle || item is not { Item.IsFolder: true }) return;
        arguments.Handled = true;
        commands.OpenTab(item.Item.FullPath);
    }

    private void OnLeftPressed(FileItemViewModel? item, MouseButtonEventArgs arguments)
    {
        pressedAt = item is null ? null : arguments.GetPosition(list);
        pressedAmongOthers = null;
        var isAmongOthers = item is not null && list.SelectedItems.Count > 1 && list.SelectedItems.Contains(item);
        if (!isAmongOthers || arguments.ClickCount > 1 || Keyboard.Modifiers != ModifierKeys.None) return;
        // The list would reduce the selection to this item before a drag of all of them could start.
        pressedAmongOthers = item;
        arguments.Handled = true;
        if (!list.IsKeyboardFocusWithin) list.Focus();
    }

    private void OnReleased()
    {
        pressedAt = null;
        if (pressedAmongOthers is not { } item) return;
        pressedAmongOthers = null;
        list.SelectOnly([item]);
    }

    private void OnRightClicked(object sender, MouseButtonEventArgs arguments)
    {
        var item = FindItem(arguments.OriginalSource);
        if (item is null) list.UnselectAll();
        else if (!list.SelectedItems.Contains(item)) list.SelectedItem = item;
        MenuRequested?.Invoke(ItemSelection.Get(list), arguments);
        arguments.Handled = true;
    }

    private void OnMouseMove(object sender, MouseEventArgs arguments)
    {
        if (pressedAt is not { } start || arguments.LeftButton != MouseButtonState.Pressed) return;
        var distance = arguments.GetPosition(list) - start;
        if (distance.Length < SystemParameters.MinimumHorizontalDragDistance * 2) return;
        pressedAt = null;
        pressedAmongOthers = null;
        var paths = ItemSelection.Get(list).Where(item => item.CanChange).Select(item => item.Item.FullPath).ToArray();
        if (paths.Length == 0) return;
        var data = new DataObject(DataFormats.FileDrop, paths);
        DragDrop.DoDragDrop(list, data, DragDropEffects.Copy | DragDropEffects.Move);
        viewModel.Refresh();
    }

    private void OnDropped(object sender, DragEventArgs arguments)
    {
        var target = FindItem(arguments.OriginalSource) is { Item.IsFolder: true } folder ? folder.Item.FullPath : getFolder();
        FileDrop.Run(arguments, target, commands);
    }
}
