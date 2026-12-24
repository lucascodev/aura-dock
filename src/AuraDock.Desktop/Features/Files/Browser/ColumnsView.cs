using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using AuraDock.Domain.Files.Places;

namespace AuraDock.Desktop.Features.Files.Browser;

// Each folder opens beside the one that has it.
internal sealed class ColumnsView : ScrollViewer
{
    // Going down a list with the arrows does not open every folder on the way.
    private static readonly TimeSpan OpenDelay = TimeSpan.FromMilliseconds(90);

    private readonly FilesViewModel viewModel;
    private readonly FilesCommands commands;
    private readonly Func<FolderList, FolderColumn> create;
    private readonly StackPanel row = new() { Orientation = Orientation.Horizontal };
    private readonly List<FolderColumn> columns = [];
    // Before the items of a large folder that are still arriving.
    private readonly DispatcherTimer opening = new(DispatcherPriority.Input) { Interval = OpenDelay };
    private FolderColumn? active;
    // The folder that the person opened from the column in use, which stays in use.
    private string? openedFromColumn;

    public ColumnsView(FilesViewModel viewModel, FilesCommands commands, Func<FolderList, FolderColumn> create)
    {
        this.viewModel = viewModel;
        this.commands = commands;
        this.create = create;
        Content = row;
        Focusable = false;
        HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
        VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
        opening.Tick += (_, _) => OpenSelected();
        SizeChanged += (_, _) => ScrollToRightEnd();
    }

    public event Action? SelectionChanged;
    public event Action<IReadOnlyList<FileItemViewModel>, MouseEventArgs>? MenuRequested;

    // The one that the person used last.
    public ItemsListBox? List => active?.Items;

    public void Show(IReadOnlyList<FolderList> folders)
    {
        var kept = 0;
        while (kept < columns.Count && kept < folders.Count && columns[kept].Folder == folders[kept]) kept++;
        var hasChanged = kept < columns.Count || kept < folders.Count;
        while (columns.Count > kept) Remove(columns[^1]);
        foreach (var folder in folders.Skip(kept)) Add(folder);
        for (var index = 0; index < columns.Count; index++) columns[index].ShowOpened(index + 1 < columns.Count ? columns[index + 1].Folder.Path : null);
        var isElsewhere = hasChanged && folders.Count > 0 && !LocationPath.Same(folders[^1].Path, openedFromColumn ?? "");
        if (active is null || isElsewhere || !columns.Contains(active)) active = columns.LastOrDefault();
        if (!hasChanged) return;
        openedFromColumn = null;
        UpdateLayout();
        ScrollToRightEnd();
    }

    public void Clear()
    {
        opening.Stop();
        while (columns.Count > 0) Remove(columns[^1]);
        active = null;
    }

    public void FocusActive() => active?.FocusSelected();

    public void GoRight()
    {
        OpenSelected();
        if (active is null || columns.IndexOf(active) + 1 is var next && next >= columns.Count) return;
        active = columns[next];
        active.SelectFirst();
        active.FocusSelected();
        Reveal(next);
    }

    public void GoLeft()
    {
        if (active is null || columns.IndexOf(active) is var index && index < 1) return;
        opening.Stop();
        var left = active;
        left.Unselect();
        active = columns[index - 1];
        if (left != columns[^1]) openedFromColumn = left.Folder.Path;
        viewModel.ReturnTo(left.Folder);
        active.FocusSelected();
        Reveal(index - 1);
        SelectionChanged?.Invoke();
    }

    private void Reveal(int index)
    {
        var left = index * FolderColumn.ColumnWidth;
        var furthest = left + FolderColumn.ColumnWidth - ViewportWidth;
        ScrollToHorizontalOffset(Math.Min(left, Math.Max(furthest, HorizontalOffset)));
    }

    private void Add(FolderList folder)
    {
        var column = create(folder);
        var mouse = new ItemsMouse(column.Items, viewModel, commands, () => folder.Path);
        mouse.MenuRequested += (selection, arguments) => ShowMenu(column, selection, arguments);
        column.Selected += () => OnSelected(column);
        column.Lost += () => SelectionChanged?.Invoke();
        column.PreviewMouseLeftButtonDown += (_, arguments) => OnPressed(column, arguments);
        column.Items.MouseDoubleClick += OnDoubleClicked;
        columns.Add(column);
        row.Children.Add(column);
    }

    private void Remove(FolderColumn column)
    {
        column.Close();
        columns.Remove(column);
        row.Children.Remove(column);
    }

    private void OnSelected(FolderColumn column)
    {
        active = column;
        opening.Stop();
        opening.Start();
        SelectionChanged?.Invoke();
    }

    private void OnPressed(FolderColumn column, MouseButtonEventArgs arguments)
    {
        var hasMoved = active != column;
        active = column;
        // The empty space of a column belongs to its folder.
        if (ItemsMouse.FindItem(arguments.OriginalSource) is null && arguments.OriginalSource is FrameworkElement { TemplatedParent: not (ScrollBar or Thumb or RepeatButton) }) Open(column.Folder);
        else if (hasMoved) SelectionChanged?.Invoke();
    }

    // A folder is already open beside this one.
    private void OnDoubleClicked(object sender, MouseButtonEventArgs arguments)
    {
        if (arguments.ChangedButton == MouseButton.Left && ItemsMouse.FindItem(arguments.OriginalSource) is { Item.IsFolder: false } item) commands.Open(item);
    }

    private void ShowMenu(FolderColumn column, IReadOnlyList<FileItemViewModel> selection, MouseEventArgs arguments)
    {
        active = column;
        if (selection.Count == 0) Open(column.Folder);
        MenuRequested?.Invoke(selection, arguments);
    }

    private void Open(FolderList folder)
    {
        opening.Stop();
        active?.Unselect();
        viewModel.ReturnTo(folder);
        SelectionChanged?.Invoke();
    }

    private void OpenSelected()
    {
        if (!opening.IsEnabled) return;
        opening.Stop();
        if (active is not { } column) return;
        if (ItemSelection.Get(column.Items) is [{ Item.IsFolder: true } folder])
        {
            if (LocationPath.Same(folder.Item.FullPath, viewModel.CurrentPath)) return;
            openedFromColumn = folder.Item.FullPath;
            viewModel.Visit(folder.Item.FullPath);
        }
        else
        {
            viewModel.ReturnTo(column.Folder);
        }
    }
}
