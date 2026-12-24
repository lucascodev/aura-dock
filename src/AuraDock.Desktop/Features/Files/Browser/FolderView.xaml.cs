using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Desktop.Features.Menus;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Desktop.Features.Files.Browser;

// The items of one folder. Each tab has its own, or two, so the selection and the scrolling are still there when it comes back.
public partial class FolderView : UserControl
{
    private const double IdleOpacity = 0.55;

    private readonly ItemShortcuts shortcuts;
    private readonly Action<IReadOnlyList<MenuEntry>, Point> showMenu;
    private Point? pressedAt;

    internal FolderView(FilesViewModel viewModel, FilesCommands commands, Action<IReadOnlyList<MenuEntry>, Point> showMenu)
    {
        ViewModel = viewModel;
        Commands = commands;
        this.showMenu = showMenu;
        Menu = new FilesMenu(viewModel, commands);
        shortcuts = new ItemShortcuts(commands);
        InitializeComponent();
        DataContext = viewModel;

        CloseSideButton.Click += (_, _) => CloseRequested?.Invoke();
        ItemsList.SelectionChanged += (_, _) => SelectionChanged?.Invoke();
        SignInButton.Click += (_, _) => commands.SignIn();
        NameHeader.Click += (_, _) => viewModel.SortBy(FileSort.Name);
        ModifiedHeader.Click += (_, _) => viewModel.SortBy(FileSort.Modified);
        SizeHeader.Click += (_, _) => viewModel.SortBy(FileSort.Size);
        ItemsList.MouseDoubleClick += OnDoubleClicked;
        ItemsList.MouseRightButtonUp += OnRightClicked;
        ItemsList.PreviewMouseDown += OnPressed;
        ItemsList.PreviewMouseLeftButtonUp += (_, _) => pressedAt = null;
        ItemsList.PreviewMouseMove += OnMouseMove;
        ItemsList.Drop += OnDropped;
    }

    // The person closed this side of the window.
    public event Action? CloseRequested;
    public event Action? SelectionChanged;

    public bool IsGrid { get; private set; } = true;

    internal FilesViewModel ViewModel { get; }
    internal FilesCommands Commands { get; }
    internal FilesMenu Menu { get; }

    // In the order of the screen, and not in the one of the clicks, because renaming numbers the items.
    internal IReadOnlyList<FileItemViewModel> Selection
    {
        get
        {
            var selected = ItemsList.SelectedItems.Cast<FileItemViewModel>().ToHashSet();
            return ViewModel.Items.Where(selected.Contains).ToList();
        }
    }

    public void FocusItems() => ItemsList.Focus();

    public void SelectAll() => ItemsList.SelectAll();

    public void InvertSelection()
    {
        var selected = Selection.ToHashSet();
        ItemsList.UnselectAll();
        foreach (var item in ViewModel.Items.Where(item => !selected.Contains(item))) ItemsList.SelectedItems.Add(item);
    }

    public void ToggleLayout()
    {
        IsGrid = !IsGrid;
        ItemsList.ItemTemplate = (DataTemplate)FindResource(IsGrid ? "GridItem" : "ListItem");
        ItemsList.ItemsPanel = (ItemsPanelTemplate)FindResource(IsGrid ? "GridPanel" : "ListPanel");
        ListHeader.Visibility = IsGrid ? Visibility.Collapsed : Visibility.Visible;
    }

    // With two folders in the window, each one tells its name and whether the commands act on it.
    public void ShowSide(bool isSplit, bool isInUse)
    {
        SideHeader.Visibility = isSplit ? Visibility.Visible : Visibility.Collapsed;
        SideTitle.Opacity = isInUse ? 1 : IdleOpacity;
        SideHeader.SetResourceReference(BackgroundProperty, isInUse ? "Fill" : "SidebarFill");
    }

    public bool TryRun(ModifierKeys modifiers, Key key) => shortcuts.TryRun(modifiers, key, Selection) || modifiers switch
    {
        ModifierKeys.None => RunKey(key),
        ModifierKeys.Control => RunControlKey(key),
        ModifierKeys.Alt => RunAltKey(key),
        _ => false
    };

    private bool RunKey(Key key)
    {
        switch (key)
        {
            case Key.Back: ViewModel.GoBack(); return true;
            case Key.F5: ViewModel.Load(); return true;
            default: return false;
        }
    }

    private bool RunControlKey(Key key)
    {
        switch (key)
        {
            case Key.K: Commands.ConnectToServer(); return true;
            case Key.N: Commands.OpenWindow(ViewModel.CurrentPath); return true;
            case Key.H: ViewModel.ShowsHidden = !ViewModel.ShowsHidden; return true;
            default: return false;
        }
    }

    private bool RunAltKey(Key key)
    {
        switch (key)
        {
            case Key.Left: ViewModel.GoBack(); return true;
            case Key.Right: ViewModel.GoForward(); return true;
            case Key.Up: ViewModel.GoUp(); return true;
            default: return false;
        }
    }

    private void OnDoubleClicked(object sender, MouseButtonEventArgs arguments)
    {
        if (arguments.ChangedButton == MouseButton.Left && FindItem(arguments.OriginalSource) is { } item) Commands.Open(item);
    }

    private void OnPressed(object sender, MouseButtonEventArgs arguments)
    {
        var item = FindItem(arguments.OriginalSource);
        if (arguments.ChangedButton == MouseButton.Left) pressedAt = item is null ? null : arguments.GetPosition(ItemsList);
        if (arguments.ChangedButton != MouseButton.Middle || item is not { Item.IsFolder: true }) return;
        arguments.Handled = true;
        Commands.OpenTab(item.Item.FullPath);
    }

    private void OnRightClicked(object sender, MouseButtonEventArgs arguments)
    {
        var item = FindItem(arguments.OriginalSource);
        if (item is null) ItemsList.UnselectAll();
        else if (!ItemsList.SelectedItems.Contains(item)) ItemsList.SelectedItem = item;
        showMenu(Menu.Create(Selection), arguments.GetPosition(this));
        arguments.Handled = true;
    }

    private void OnMouseMove(object sender, MouseEventArgs arguments)
    {
        if (pressedAt is not { } start || arguments.LeftButton != MouseButtonState.Pressed || Selection.Count == 0) return;
        var distance = arguments.GetPosition(ItemsList) - start;
        if (distance.Length < SystemParameters.MinimumHorizontalDragDistance * 2) return;
        pressedAt = null;
        var paths = Selection.Where(item => item.CanChange).Select(item => item.Item.FullPath).ToArray();
        if (paths.Length == 0) return;
        var data = new DataObject(DataFormats.FileDrop, paths);
        DragDrop.DoDragDrop(ItemsList, data, DragDropEffects.Copy | DragDropEffects.Move);
        ViewModel.Refresh();
    }

    private void OnDropped(object sender, DragEventArgs arguments)
    {
        var target = FindItem(arguments.OriginalSource) is { Item.IsFolder: true } folder ? folder.Item.FullPath : ViewModel.CurrentPath;
        FileDrop.Run(arguments, target, Commands);
    }

    private static FileItemViewModel? FindItem(object source) => (source as FrameworkElement)?.DataContext as FileItemViewModel;
}
