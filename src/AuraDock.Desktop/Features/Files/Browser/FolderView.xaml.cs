using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Features.Files.Previews;
using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Desktop.Features.Menus;
using AuraDock.UseCases.Files.Browsing;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Desktop.Features.Files.Browser;

// The items of one folder. Each tab has its own, or two, so the selection and the scrolling are still there when it comes back.
public partial class FolderView : UserControl
{
    private const double IdleOpacity = 0.55;

    private readonly ItemShortcuts shortcuts;
    private readonly Action<IReadOnlyList<MenuEntry>, Point> showMenu;
    private readonly LargePreview preview;
    private readonly GroupStyle[] groupStyles;
    private Point? pressedAt;

    internal FolderView(FilesViewModel viewModel, FilesCommands commands, IFileTools tools, Action<IReadOnlyList<MenuEntry>, Point> showMenu)
    {
        ViewModel = viewModel;
        Commands = commands;
        this.showMenu = showMenu;
        Menu = new FilesMenu(viewModel, commands);
        shortcuts = new ItemShortcuts(commands);
        InitializeComponent();
        DataContext = viewModel;
        preview = new LargePreview(tools);
        PreviewArea.Content = preview;
        groupStyles = [.. ItemsList.GroupStyle];
        viewModel.PropertyChanged += (_, _) => SelectForPreview();

        CloseSideButton.Click += (_, _) => CloseRequested?.Invoke();
        ItemsList.SelectionChanged += OnSelectionChanged;
        ItemsList.PreviewMouseWheel += OnWheel;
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

    public FolderLayout Layout { get; private set; } = FolderLayout.Icons;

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

    public void SetLayout(FolderLayout layout)
    {
        if (layout == Layout) return;
        Layout = layout;
        var (item, panel) = layout switch
        {
            FolderLayout.List => ("ListItem", "ListPanel"),
            FolderLayout.Gallery => ("GalleryItem", "GalleryPanel"),
            _ => ("GridItem", "GridPanel")
        };
        ItemsList.ItemTemplate = (DataTemplate)FindResource(item);
        ItemsList.ItemsPanel = (ItemsPanelTemplate)FindResource(panel);
        ListHeader.Visibility = layout == FolderLayout.List ? Visibility.Visible : Visibility.Collapsed;
        ArrangeGallery(layout == FolderLayout.Gallery);
    }

    // The files go to one line at the bottom, below the one in use.
    private void ArrangeGallery(bool isGallery)
    {
        PreviewArea.Visibility = isGallery ? Visibility.Visible : Visibility.Collapsed;
        PreviewRow.Height = isGallery ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        ItemsRow.Height = isGallery ? GridLength.Auto : new GridLength(1, GridUnitType.Star);
        ScrollViewer.SetHorizontalScrollBarVisibility(ItemsList, isGallery ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled);
        ScrollViewer.SetVerticalScrollBarVisibility(ItemsList, isGallery ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto);
        // Without a style for them, the list does not show the titles of the groups, which have no place in one line.
        ItemsList.GroupStyle.Clear();
        if (!isGallery) foreach (var style in groupStyles) ItemsList.GroupStyle.Add(style);
        preview.Clear();
        SelectForPreview();
        UpdatePreview();
    }

    // The gallery always shows one of the files.
    private void SelectForPreview()
    {
        if (Layout == FolderLayout.Gallery && ItemsList is { SelectedItem: null, Items.Count: > 0 }) ItemsList.SelectedIndex = 0;
    }

    private void UpdatePreview()
    {
        if (Layout != FolderLayout.Gallery) return;
        if (ItemsList.SelectedItem is FileItemViewModel item) preview.Show(item);
        else preview.Clear();
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs arguments)
    {
        UpdatePreview();
        SelectionChanged?.Invoke();
    }

    // The wheel of most mice only goes up and down.
    private void OnWheel(object sender, MouseWheelEventArgs arguments)
    {
        if (Layout != FolderLayout.Gallery || Keyboard.Modifiers != ModifierKeys.None || FindScroll(ItemsList) is not { } scroll) return;
        arguments.Handled = true;
        if (arguments.Delta > 0) scroll.LineLeft();
        else scroll.LineRight();
    }

    private static ScrollViewer? FindScroll(DependencyObject parent)
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
        {
            var child = VisualTreeHelper.GetChild(parent, index);
            if ((child as ScrollViewer ?? FindScroll(child)) is { } found) return found;
        }
        return null;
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
