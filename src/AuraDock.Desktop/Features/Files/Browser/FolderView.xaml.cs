using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Features.Files.Previews;
using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Domain.Files.Places;
using AuraDock.UseCases.Files.Browsing;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Desktop.Features.Files.Browser;

// The items of one folder. Each tab has its own, or two, so the selection and the scrolling are still there when it comes back.
public partial class FolderView : UserControl
{
    private const double IdleOpacity = 0.55;
    // Room for the preview of a file beside its column.
    private const double SpaceAfterColumns = 240;

    private readonly ItemShortcuts shortcuts;
    private readonly Action<IReadOnlyList<MenuEntry>, Point> showMenu;
    private readonly LargePreview preview;
    private readonly ColumnsView columns;
    private readonly GroupStyle groupStyle;
    private FolderLayout shownLayout = FolderLayout.Icons;

    internal FolderView(FilesViewModel viewModel, FilesCommands commands, IFileTools tools, Action<IReadOnlyList<MenuEntry>, Point> showMenu)
    {
        ViewModel = viewModel;
        Commands = commands;
        this.showMenu = showMenu;
        Menu = new FilesMenu(viewModel, commands);
        shortcuts = new ItemShortcuts(commands);
        InitializeComponent();
        DataContext = viewModel;
        groupStyle = (GroupStyle)FindResource("GroupTitles");
        PreviewArea.Content = preview = new LargePreview(tools);
        ColumnsArea.Content = columns = new ColumnsView(viewModel, commands, CreateColumn);

        CloseSideButton.Click += (_, _) => CloseRequested?.Invoke();
        SignInButton.Click += (_, _) => commands.SignIn();
        NameHeader.Click += (_, _) => SortBy(FileSort.Name);
        ModifiedHeader.Click += (_, _) => SortBy(FileSort.Modified);
        SizeHeader.Click += (_, _) => SortBy(FileSort.Size);
        ItemsList.SelectionChanged += (_, _) => OnSelectionChanged();
        ItemsList.MouseDoubleClick += OnDoubleClicked;
        ItemsList.PreviewMouseWheel += OnWheel;
        new ItemsMouse(ItemsList, viewModel, commands, () => viewModel.CurrentPath).MenuRequested += ShowMenu;
        columns.SelectionChanged += OnSelectionChanged;
        columns.MenuRequested += ShowMenu;
        Body.SizeChanged += (_, _) => columns.MaxWidth = Math.Max(FolderColumn.ColumnWidth, Body.ActualWidth - SpaceAfterColumns);
        viewModel.PropertyChanged += (_, _) => UpdateLayoutOfFolder();
        UpdateGroupTitles();
    }

    // The person closed this side of the window.
    public event Action? CloseRequested;
    public event Action? SelectionChanged;
    // The person chose how to sort the folders.
    public event Action? OrderChosen;

    public FolderLayout Layout { get; private set; } = FolderLayout.Icons;

    internal FilesViewModel ViewModel { get; }
    internal FilesCommands Commands { get; }
    internal FilesMenu Menu { get; }
    internal IReadOnlyList<FileItemViewModel> Selection => ItemSelection.Get(ActiveList);

    private ItemsListBox ActiveList => shownLayout == FolderLayout.Columns && columns.List is { } list ? list : ItemsList;

    public void FocusItems()
    {
        if (shownLayout == FolderLayout.Columns) columns.FocusActive();
        else ItemsList.Focus();
    }

    public void SelectAll() => ActiveList.SelectAll();

    public void InvertSelection() => ItemSelection.Invert(ActiveList);

    public void SelectByPattern()
    {
        var list = ActiveList;
        if (Commands.AskPattern(list.Items.Cast<FileItemViewModel>().Select(item => item.Item.Name).ToList()) is not { } pattern) return;
        ItemSelection.Set(list, item => pattern.Matches(item.Item.Name));
        FocusItems();
        if (Selection is [var first, ..]) list.ScrollIntoView(first);
    }

    internal IReadOnlyList<MenuEntry> CreateSelectionEntries() =>
    [
        new(T("Select all"), SelectAll, "Ctrl+A"),
        new(T("Select by pattern…"), SelectByPattern, "Ctrl+S"),
        new(T("Invert selection"), InvertSelection, "Ctrl+Shift+I")
    ];

    public void SetLayout(FolderLayout layout)
    {
        if (layout == Layout) return;
        Layout = layout;
        ViewModel.UsesColumns = layout == FolderLayout.Columns;
        UpdateLayoutOfFolder();
    }

    internal void ChooseOrder(FolderOrder order)
    {
        ViewModel.SetOrder(order);
        if (ViewModel.CurrentPath != LocationPath.Recent) OrderChosen?.Invoke();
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
        ModifierKeys.Control | ModifierKeys.Shift => RunControlShiftKey(key),
        _ => false
    };

    // A second click in the same column turns the order around.
    private void SortBy(FileSort sort) => ChooseOrder(new FolderOrder(sort, ViewModel.Order == new FolderOrder(sort, false)));

    private bool RunKey(Key key)
    {
        switch (key)
        {
            case Key.Back: ViewModel.GoBack(); return true;
            case Key.F5: ViewModel.Reload(); return true;
            case Key.Right when shownLayout == FolderLayout.Columns: columns.GoRight(); return true;
            case Key.Left when shownLayout == FolderLayout.Columns: columns.GoLeft(); return true;
            default: return false;
        }
    }

    private bool RunControlKey(Key key)
    {
        switch (key)
        {
            case Key.S: SelectByPattern(); return true;
            case Key.K: Commands.ConnectToServer(); return true;
            case Key.N: Commands.OpenWindow(ViewModel.CurrentPath); return true;
            case Key.H: ViewModel.ShowsHidden = !ViewModel.ShowsHidden; return true;
            default: return false;
        }
    }

    private bool RunControlShiftKey(Key key)
    {
        if (key != Key.I) return false;
        InvertSelection();
        return true;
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

    private void UpdateLayoutOfFolder()
    {
        // What was found comes from many folders, and has no place in the columns.
        var layout = Layout == FolderLayout.Columns && ViewModel.IsShowingSearch ? FolderLayout.List : Layout;
        if (layout != shownLayout)
        {
            shownLayout = layout;
            ApplyLayout();
        }
        UpdateGroupTitles();
        if (layout == FolderLayout.Columns) columns.Show(ViewModel.Columns);
        // The gallery always shows one of the files.
        if (layout == FolderLayout.Gallery && ItemsList is { SelectedItem: null, Items.Count: > 0 }) ItemsList.SelectedIndex = 0;
        UpdatePreview();
    }

    private void ApplyLayout()
    {
        var isGallery = shownLayout == FolderLayout.Gallery;
        var isColumns = shownLayout == FolderLayout.Columns;
        var (item, panel) = shownLayout switch
        {
            FolderLayout.List => ("ListItem", "ListPanel"),
            FolderLayout.Gallery => ("GalleryItem", "GalleryPanel"),
            _ => ("GridItem", "GridPanel")
        };
        ItemsList.ItemTemplate = (DataTemplate)FindResource(item);
        ItemsList.ItemsPanel = (ItemsPanelTemplate)FindResource(panel);
        ItemsList.Visibility = isColumns ? Visibility.Collapsed : Visibility.Visible;
        ListHeader.Visibility = shownLayout == FolderLayout.List ? Visibility.Visible : Visibility.Collapsed;
        ColumnsArea.Visibility = isColumns ? Visibility.Visible : Visibility.Collapsed;
        PreviewRow.Height = isGallery || isColumns ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        // An automatic row would let the columns grow without limit, and create every item of a large folder.
        ItemsRow.Height = shownLayout switch
        {
            FolderLayout.Gallery => GridLength.Auto,
            FolderLayout.Columns => new GridLength(0),
            _ => new GridLength(1, GridUnitType.Star)
        };
        ScrollViewer.SetHorizontalScrollBarVisibility(ItemsList, isGallery ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled);
        ScrollViewer.SetVerticalScrollBarVisibility(ItemsList, isGallery ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto);
        if (!isColumns) columns.Clear();
    }

    // With a style for the groups, WPF stacks the items in one column even when there are no groups.
    // The titles also have no place in the single line of the gallery.
    private void UpdateGroupTitles()
    {
        var showsTitles = ViewModel.Grouping != FileGrouping.None && shownLayout != FolderLayout.Gallery;
        if (showsTitles == ItemsList.GroupStyle.Count > 0) return;
        if (showsTitles) ItemsList.GroupStyle.Add(groupStyle);
        else ItemsList.GroupStyle.Clear();
    }

    private FolderColumn CreateColumn(FolderList folder) => new(folder, (DataTemplate)FindResource("ColumnItem"), (Style)FindResource("RowContainer"), groupStyle);

    private void UpdatePreview()
    {
        var item = shownLayout switch
        {
            FolderLayout.Gallery => ItemsList.SelectedItem as FileItemViewModel,
            FolderLayout.Columns when Selection is [{ Item.IsFolder: false } file] => file,
            _ => null
        };
        PreviewArea.Visibility = item is null ? Visibility.Collapsed : Visibility.Visible;
        if (item is null) preview.Clear();
        else preview.Show(item);
    }

    private void OnSelectionChanged()
    {
        UpdatePreview();
        SelectionChanged?.Invoke();
    }

    private void ShowMenu(IReadOnlyList<FileItemViewModel> selection, MouseEventArgs arguments) 
    {
        var position = arguments.GetPosition(this);
        showMenu(Menu.Create(selection, () => showMenu(Menu.CreateForTemplates(), position)), position);
    }

    private void OnDoubleClicked(object sender, MouseButtonEventArgs arguments)
    {
        if (arguments.ChangedButton == MouseButton.Left && ItemsMouse.FindItem(arguments.OriginalSource) is { } item) Commands.Open(item);
    }

    // The wheel of most mice only goes up and down.
    private void OnWheel(object sender, MouseWheelEventArgs arguments)
    {
        if (shownLayout != FolderLayout.Gallery || Keyboard.Modifiers != ModifierKeys.None || FindScroll(ItemsList) is not { } scroll) return;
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
}
