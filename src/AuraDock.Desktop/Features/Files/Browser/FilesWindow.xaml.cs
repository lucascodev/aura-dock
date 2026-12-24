using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Desktop.Features.Files.Browser;

public partial class FilesWindow : Window
{
    private readonly FilesViewModel viewModel;
    private readonly FilesActions actions;
    private readonly FilesCommands commands;
    private readonly FilesMenu menu;
    private readonly ItemShortcuts shortcuts;
    private Point? pressedAt;
    private Rect? restoredBounds;
    private bool isGrid = true;
    private IReadOnlyList<PlaceViewModel>? shownPlaces;

    internal FilesWindow(FilesViewModel viewModel, FilesServices services, ShellTheme theme, FilesActions actions)
    {
        this.viewModel = viewModel;
        this.actions = actions;
        commands = new FilesCommands(this, viewModel, services, theme, actions);
        menu = new FilesMenu(viewModel, commands);
        shortcuts = new ItemShortcuts(commands);
        WindowPalette.Apply(Resources, theme);
        InitializeComponent();
        WindowPalette.Apply(Resources, theme);
        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        DataContext = viewModel;
        UpdatePlaces();

        SourceInitialized += (_, _) => WindowGlass.Apply(this, theme.Files.Mode == ColorMode.Dark);
        Activated += (_, _) => viewModel.RefreshIfFast();
        viewModel.PropertyChanged += OnFolderChanged;
        RegionalDisplay.Changed += viewModel.UpdateFormats;
        Closed += (_, _) => RegionalDisplay.Changed -= viewModel.UpdateFormats;
        ConnectWindowButtons();
        WindowControls.MoveFromSidebar(this, theme, SidebarHandle, Toolbar);
        ConnectNavigation();
    }

    private void ConnectWindowButtons()
    {
        CloseButton.Click += (_, _) => Close();
        MinimizeButton.Click += (_, _) => WindowState = WindowState.Minimized;
        ZoomButton.Click += (_, _) => ToggleZoom();
        SidebarHandle.MouseLeftButtonDown += OnHandlePressed;
        Toolbar.MouseLeftButtonDown += OnHandlePressed;
    }

    private void ConnectNavigation()
    {
        BackButton.Click += (_, _) => viewModel.GoBack();
        ForwardButton.Click += (_, _) => viewModel.GoForward();
        UpButton.Click += (_, _) => viewModel.GoUp();
        NewFolderButton.Click += (_, _) => commands.CreateFolder();
        ViewButton.Click += (_, _) => ToggleView();
        SortButton.Click += (_, _) => ShowSortMenu();
        MoreButton.Click += (_, _) => ShowToolsMenu();
        ConnectButton.Click += (_, _) => commands.ConnectToServer();
        SignInButton.Click += (_, _) => commands.SignIn();
        TitleText.MouseLeftButtonDown += OnTitlePressed;
        AddressInput.PreviewKeyDown += OnAddressKeyDown;
        AddressInput.LostKeyboardFocus += (_, _) => HideAddress();
        SearchInput.PreviewKeyDown += OnSearchKeyDown;
        TrailList.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnTrailClicked));
        NameHeader.Click += (_, _) => viewModel.SortBy(FileSort.Name);
        ModifiedHeader.Click += (_, _) => viewModel.SortBy(FileSort.Modified);
        SizeHeader.Click += (_, _) => viewModel.SortBy(FileSort.Size);
        PlacesList.PreviewMouseLeftButtonUp += OnPlaceClicked;
        PlacesList.PreviewMouseRightButtonDown += (_, arguments) => arguments.Handled = true;
        PlacesList.PreviewMouseRightButtonUp += OnPlaceRightClicked;
        ItemsList.MouseDoubleClick += (_, arguments) => OpenItem(FindItem(arguments.OriginalSource));
        ItemsList.MouseRightButtonUp += OnItemsRightClicked;
        ItemsList.PreviewMouseLeftButtonDown += (_, arguments) => pressedAt = FindItem(arguments.OriginalSource) is null ? null : arguments.GetPosition(ItemsList);
        ItemsList.PreviewMouseLeftButtonUp += (_, _) => pressedAt = null;
        ItemsList.PreviewMouseMove += OnItemsMouseMove;
        ItemsList.Drop += OnItemsDropped;
        PreviewKeyDown += OnKeyDown;
    }

    private void ToggleZoom()
    {
        if (restoredBounds is { } bounds)
        {
            SetBounds(bounds);
            restoredBounds = null;
            return;
        }
        restoredBounds = new Rect(Left, Top, Width, Height);
        SetBounds(SystemParameters.WorkArea);
    }

    private void SetBounds(Rect bounds)
    {
        Left = bounds.Left;
        Top = bounds.Top;
        Width = bounds.Width;
        Height = bounds.Height;
    }

    private void ToggleView()
    {
        isGrid = !isGrid;
        ItemsList.ItemTemplate = (DataTemplate)FindResource(isGrid ? "GridItem" : "ListItem");
        ItemsList.ItemsPanel = (ItemsPanelTemplate)FindResource(isGrid ? "GridPanel" : "ListPanel");
        ListHeader.Visibility = isGrid ? Visibility.Collapsed : Visibility.Visible;
    }

    private void ShowSortMenu()
    {
        (string Text, FileSort Sort)[] options = [(T("Name"), FileSort.Name), (T("Date modified"), FileSort.Modified), (T("Size"), FileSort.Size), (T("Type"), FileSort.Type)];
        var entries = options.Select(option => new MenuEntry(option.Text, () => viewModel.Sort = option.Sort, viewModel.Sort == option.Sort ? T("Current") : "")).ToList();
        entries.Add(MenuEntry.Separator);
        entries.Add(new MenuEntry(T("Reverse order"), () => viewModel.IsReversed = !viewModel.IsReversed, viewModel.IsReversed ? T("Active", "feminine") : ""));
        ShowMenuBelow(SortButton, entries);
    }

    private void ShowToolsMenu() => ShowMenuBelow(MoreButton, menu.CreateTools(ShowAddress, ItemsList.SelectAll, InvertSelection));

    private void ShowMenuBelow(FrameworkElement anchor, IReadOnlyList<MenuEntry> entries)
    {
        var origin = anchor.TranslatePoint(new Point(0, anchor.ActualHeight), this);
        actions.ShowMenu(entries, new Point(Left + origin.X, Top + origin.Y));
    }

    private void InvertSelection()
    {
        var selected = Selection.ToHashSet();
        ItemsList.UnselectAll();
        foreach (var item in viewModel.Items.Where(item => !selected.Contains(item))) ItemsList.SelectedItems.Add(item);
    }

    private void ShowAddress()
    {
        AddressInput.Text = LocationPath.IsVirtual(viewModel.CurrentPath) ? "" : viewModel.CurrentPath;
        AddressInput.Visibility = Visibility.Visible;
        TitleText.Visibility = Visibility.Collapsed;
        // The menu that called this is still closing and would take the focus back.
        Dispatcher.BeginInvoke(DispatcherPriority.Input, () =>
        {
            AddressInput.Focus();
            AddressInput.SelectAll();
        });
    }

    private void HideAddress()
    {
        AddressInput.Visibility = Visibility.Collapsed;
        TitleText.Visibility = Visibility.Visible;
    }

    private void OnTitlePressed(object sender, MouseButtonEventArgs arguments)
    {
        arguments.Handled = true;
        ShowAddress();
    }

    private void OnAddressKeyDown(object sender, KeyEventArgs arguments)
    {
        if (arguments.Key is not (Key.Enter or Key.Escape)) return;
        arguments.Handled = true;
        var address = AddressInput.Text;
        ItemsList.Focus();
        HideAddress();
        if (arguments.Key == Key.Enter) commands.GoTo(address);
    }

    private void OnSearchKeyDown(object sender, KeyEventArgs arguments)
    {
        if (arguments.Key is not (Key.Enter or Key.Escape)) return;
        arguments.Handled = true;
        if (arguments.Key == Key.Enter)
        {
            viewModel.SearchSubfolders();
            return;
        }
        viewModel.Query = "";
        ItemsList.Focus();
    }

    private void OnTrailClicked(object sender, RoutedEventArgs arguments)
    {
        if ((arguments.OriginalSource as FrameworkElement)?.DataContext is BreadcrumbViewModel crumb) viewModel.Visit(crumb.Path);
    }

    private void UpdatePlaces()
    {
        if (!ReferenceEquals(shownPlaces, viewModel.Places))
        {
            shownPlaces = viewModel.Places;
            var view = new ListCollectionView(shownPlaces.ToList());
            view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(PlaceViewModel.Section)));
            PlacesList.ItemsSource = view;
        }
        PlacesList.SelectedItem = viewModel.CurrentPlace;
    }

    private void OnHandlePressed(object sender, MouseButtonEventArgs arguments)
    {
        if (arguments.ClickCount == 2)
        {
            ToggleZoom();
            return;
        }
        var origin = new Point(Left, Top);
        DragMove();
        if (new Point(Left, Top) != origin) restoredBounds = null;
    }

    private void OnPlaceClicked(object sender, MouseButtonEventArgs arguments)
    {
        if ((arguments.OriginalSource as FrameworkElement)?.DataContext is PlaceViewModel place) viewModel.Visit(place.Place.Path);
    }

    private void OnPlaceRightClicked(object sender, MouseButtonEventArgs arguments)
    {
        if ((arguments.OriginalSource as FrameworkElement)?.DataContext is not PlaceViewModel place) return;
        arguments.Handled = true;
        var pointer = arguments.GetPosition(this);
        actions.ShowMenu(menu.CreateForPlace(place.Place), new Point(Left + pointer.X, Top + pointer.Y));
    }

    private void OnFolderChanged(object? sender, PropertyChangedEventArgs arguments)
    {
        UpdatePlaces();
        Title = viewModel.Title;
    }

    // In the order of the screen, and not in the one of the clicks, because renaming numbers the items.
    private IReadOnlyList<FileItemViewModel> Selection
    {
        get
        {
            var selected = ItemsList.SelectedItems.Cast<FileItemViewModel>().ToHashSet();
            return viewModel.Items.Where(selected.Contains).ToList();
        }
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        if (SearchInput.IsKeyboardFocusWithin || AddressInput.IsKeyboardFocusWithin) return;
        var key = arguments.Key == Key.System ? arguments.SystemKey : arguments.Key;
        arguments.Handled = shortcuts.TryRun(Keyboard.Modifiers, key, Selection) || Keyboard.Modifiers switch
        {
            ModifierKeys.None => RunKey(key),
            ModifierKeys.Control => RunControlKey(key),
            ModifierKeys.Alt => RunAltKey(key),
            _ => false
        };
    }

    private bool RunKey(Key key)
    {
        switch (key)
        {
            case Key.Back: viewModel.GoBack(); return true;
            case Key.F5: viewModel.Load(); return true;
            default: return false;
        }
    }

    private bool RunControlKey(Key key)
    {
        switch (key)
        {
            case Key.F: SearchInput.Focus(); return true;
            case Key.L: ShowAddress(); return true;
            case Key.K: commands.ConnectToServer(); return true;
            case Key.N: commands.OpenWindow(viewModel.CurrentPath); return true;
            case Key.H: viewModel.ShowsHidden = !viewModel.ShowsHidden; return true;
            case Key.W: Close(); return true;
            default: return false;
        }
    }

    private bool RunAltKey(Key key)
    {
        switch (key)
        {
            case Key.Left: viewModel.GoBack(); return true;
            case Key.Right: viewModel.GoForward(); return true;
            case Key.Up: viewModel.GoUp(); return true;
            default: return false;
        }
    }

    private void OnItemsRightClicked(object sender, MouseButtonEventArgs arguments)
    {
        var item = FindItem(arguments.OriginalSource);
        if (item is null) ItemsList.UnselectAll();
        else if (!ItemsList.SelectedItems.Contains(item)) ItemsList.SelectedItem = item;
        var pointer = arguments.GetPosition(this);
        actions.ShowMenu(menu.Create(Selection), new Point(Left + pointer.X, Top + pointer.Y));
        arguments.Handled = true;
    }

    private void OnItemsMouseMove(object sender, MouseEventArgs arguments)
    {
        if (pressedAt is not { } start || arguments.LeftButton != MouseButtonState.Pressed || Selection.Count == 0) return;
        var distance = arguments.GetPosition(ItemsList) - start;
        if (distance.Length < SystemParameters.MinimumHorizontalDragDistance * 2) return;
        pressedAt = null;
        var paths = Selection.Where(item => item.CanChange).Select(item => item.Item.FullPath).ToArray();
        if (paths.Length == 0) return;
        var data = new DataObject(DataFormats.FileDrop, paths);
        DragDrop.DoDragDrop(ItemsList, data, DragDropEffects.Copy | DragDropEffects.Move);
        viewModel.Refresh();
    }

    private void OnItemsDropped(object sender, DragEventArgs arguments)
    {
        var target = FindItem(arguments.OriginalSource) is { Item.IsFolder: true } folder ? folder.Item.FullPath : viewModel.CurrentPath;
        FileDrop.Run(arguments, target, commands);
    }

    private void OpenItem(FileItemViewModel? item)
    {
        if (item is not null) commands.Open(item);
    }

    private static FileItemViewModel? FindItem(object source) => (source as FrameworkElement)?.DataContext as FileItemViewModel;
}
