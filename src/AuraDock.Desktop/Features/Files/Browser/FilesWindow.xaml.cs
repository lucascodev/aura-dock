using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Common.Tabs;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Desktop.Features.Terminal;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Desktop.Features.Files.Browser;

public partial class FilesWindow : Window, IThemedWindow
{
    private readonly Func<FilesTheme, string?, double, FilesViewModel> openFolder;
    private readonly FilesServices services;
    private readonly FilesActions actions;
    private readonly TabStrip strip;
    private readonly TabGroup<FilesTab> tabs;
    private readonly ClosedTabs closedTabs = new();
    private readonly FilesZoom zoom;
    private readonly FilesPanels panels;
    private readonly SidebarButtons buttons;
    private readonly FolderFooter footer;
    private ShellTheme theme;
    private Rect? restoredBounds;
    private IReadOnlyList<PlaceViewModel>? shownPlaces;

    internal FilesWindow(Func<FilesTheme, string?, double, FilesViewModel> openFolder, FilesServices services, ShellTheme theme, FilesActions actions, Func<string, Action<string>, TerminalPanel> createTerminal, string? start)
    {
        WindowIdentity.Set(this, OwnApp.Files);
        this.openFolder = openFolder;
        this.services = services;
        this.theme = theme;
        this.actions = actions with { OpenTab = path => AddTab(path) };
        WindowPalette.Apply(Resources, theme);
        InitializeComponent();
        WindowLook.Apply(this, theme);
        strip = new TabStrip(CreateAddButton()) { Margin = new Thickness(6, 0, 6, 0) };
        TabBar.Child = strip;
        zoom = new FilesZoom(services.FolderView);
        zoom.Changed += ApplyZoom;
        tabs = new TabGroup<FilesTab>(strip);
        tabs.Selected += ShowTab;
        panels = CreatePanels(createTerminal);
        footer = new FolderFooter(SelectionText, SpaceText, services.DiskSpace);

        SourceInitialized += (_, _) => WindowGlass.Apply(this, theme.Files.Mode == ColorMode.Dark);
        Activated += (_, _) => RefreshIfFast();
        services.History.Changed += OnFilesChanged;
        Closing += OnClosing;
        RegionalDisplay.Changed += UpdateFormats;
        Closed += OnClosed;
        // Before the first folder, because the title of the window becomes the name of it.
        buttons = new SidebarButtons(this, SidebarHandle, Toolbar);
        buttons.Apply(theme);
        tabs.Select(AddTab(start));
        ConnectWindowButtons();
        ConnectNavigation();
    }

    // The window never stays open without a tab.
    private FolderPanes Panes => tabs.Current!.Panes;
    private FolderView Folder => Panes.Active;
    private FilesViewModel ViewModel => Folder.ViewModel;
    private IEnumerable<FilesViewModel> Folders => tabs.Tabs.SelectMany(tab => tab.Panes.Views).Select(view => view.ViewModel);

    public void Apply(ShellTheme updated)
    {
        if (WindowLook.IsSame(theme, updated)) return;
        theme = updated;
        WindowLook.Apply(this, theme);
        buttons.Apply(theme);
        foreach (var folder in Folders) folder.SetTheme(theme.Files);
        panels.RedrawInformation();
    }

    internal void SetFavorites(IReadOnlyList<string> favorites)
    {
        foreach (var folder in Folders) folder.SetFavorites(favorites);
    }

    private FilesTab AddTab(string? path) => AddTab(path, tabs.Tabs.Count);

    private FilesTab AddTab(string? path, int index)
    {
        var panes = new FolderPanes(CreateView, path) { Visibility = Visibility.Collapsed };
        var tab = new FilesTab(panes);
        tab.CloseRequested += () => CloseTab(tab);
        panes.Changed += () =>
        {
            if (tab == tabs.Current) ShowFolder();
        };
        panes.SelectionChanged += () =>
        {
            if (tab != tabs.Current) return;
            footer.ShowSelection(Folder.Selection);
            panels.UpdateInformation();
        };
        FolderArea.Children.Add(panes);
        tabs.Insert(tab, index);
        UpdateTabBar();
        return tab;
    }

    private FolderView CreateView(string? path, Func<FilesViewModel?> findOtherSide)
    {
        var viewModel = openFolder(theme.Files, path, zoom.Value);
        var settings = services.FolderView.Load();
        viewModel.Grouping = settings.Grouping;
        viewModel.SetOrderOfFolders(new FolderOrder(settings.Sort, settings.IsReversed));
        var commands = new FilesCommands(this, viewModel, services, () => theme, actions with { FindOtherSide = findOtherSide });
        var view = new FolderView(viewModel, commands, services.Tools, ShowMenu);
        view.SetLayout(settings.Layout);
        view.OrderChosen += () => services.FolderView.Save(services.FolderView.Load() with { Sort = viewModel.Order.Sort, IsReversed = viewModel.Order.IsReversed });
        return view;
    }

    private FilesPanels CreatePanels(Func<string, Action<string>, TerminalPanel> createTerminal)
    {
        const double smallestFolder = 100;
        const double smallestTerminal = 80;
        var settings = services.FolderView.Load();
        // In a low window, the terminal gives way instead of leaving its last lines outside.
        Body.SizeChanged += (_, _) => TerminalRow.MaxHeight = Math.Max(smallestTerminal, Body.ActualHeight - smallestFolder);
        return new FilesPanels(
            PanelSlot.Create(InformationArea, InformationColumn, FolderViewSettings.SmallestPanel, settings.InformationWidth),
            PanelSlot.Create(TerminalArea, TerminalRow, smallestTerminal, settings.TerminalHeight),
            services,
            createTerminal,
            () => Panes);
    }

    private void AddTabInFront() => tabs.Select(AddTab(ViewModel.CurrentPath));

    private void CloseTab(FilesTab tab)
    {
        if (tabs.Tabs.Count == 1)
        {
            Close();
            return;
        }
        closedTabs.Add(tabs.IndexOf(tab), tab.Panes);
        tabs.Remove(tab);
        FolderArea.Children.Remove(tab.Panes);
        tab.Close();
        UpdateTabBar();
    }

    private void ReopenTab()
    {
        if (closedTabs.Take() is not { } closed) return;
        var tab = AddTab(closed.Sides[0].Path, closed.Index);
        tab.Panes.Restore(closed);
        tabs.Select(tab);
    }

    private List<MenuEntry> CreateTabEntries()
    {
        var entries = new List<MenuEntry> { new(T("New tab"), AddTabInFront, "Ctrl+T") };
        if (closedTabs.HasAny) entries.Add(new MenuEntry(T("Reopen the closed tab"), ReopenTab, "Ctrl+Shift+T"));
        return entries;
    }

    // With one tab there is nothing to choose, and the window stays as it always was.
    private void UpdateTabBar() => TabBar.Visibility = tabs.Tabs.Count > 1 ? Visibility.Visible : Visibility.Collapsed;

    private void ShowTab(FilesTab tab)
    {
        foreach (var other in tabs.Tabs) other.Panes.Visibility = other == tab ? Visibility.Visible : Visibility.Collapsed;
        ShowFolder();
        if (!IsLoaded) return;
        Panes.RefreshIfFast();
        // The list only takes the focus after it is on the screen.
        Dispatcher.BeginInvoke(DispatcherPriority.Input, Folder.FocusItems);
    }

    private void ShowFolder()
    {
        if (DataContext != ViewModel)
        {
            HideAddress();
            DataContext = ViewModel;
        }
        UpdatePlaces();
        Title = ViewModel.Title;
        footer.ShowSelection(Folder.Selection);
        footer.ShowSpace(ViewModel.CurrentPath);
        panels.Update();
    }

    private void RefreshIfFast()
    {
        Panes.RefreshIfFast();
        footer.ShowSpace(ViewModel.CurrentPath);
    }

    // Copying to a subfolder takes space without changing what this folder shows.
    private void OnFilesChanged() => Dispatcher.BeginInvoke(() => footer.ShowSpace(ViewModel.CurrentPath));

    private Button CreateAddButton()
    {
        var button = new Button { Style = (Style)FindResource("ToolButton"), Content = "\uE710", ToolTip = T("New tab (Ctrl+T)"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 0, 0) };
        button.Click += (_, _) => AddTabInFront();
        return button;
    }

    private void ApplyZoom()
    {
        foreach (var folder in Folders) folder.SetZoom(zoom.Value);
    }

    private void UpdateFormats()
    {
        foreach (var folder in Folders) folder.UpdateFormats();
    }

    private void OnClosing(object? sender, CancelEventArgs arguments)
    {
        arguments.Cancel = panels.IsBusy && !Confirmation.Ask(this, T("A command is running. Close anyway?"), "Terminal", true);
    }

    private void OnClosed(object? sender, EventArgs arguments)
    {
        RegionalDisplay.Changed -= UpdateFormats;
        services.History.Changed -= OnFilesChanged;
        footer.Close();
        zoom.SaveNow();
        panels.Close();
        foreach (var tab in tabs.Tabs) tab.Close();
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
        BackButton.Click += (_, _) => ViewModel.GoBack();
        ForwardButton.Click += (_, _) => ViewModel.GoForward();
        UpButton.Click += (_, _) => ViewModel.GoUp();
        NewFolderButton.Click += (_, _) => Folder.Commands.CreateFolder();
        ViewButton.Click += (_, _) => ShowLayoutMenu();
        SortButton.Click += (_, _) => ShowSortMenu();
        MoreButton.Click += (_, _) => ShowToolsMenu();
        ConnectButton.Click += (_, _) => Folder.Commands.ConnectToServer();
        TitleText.MouseLeftButtonDown += OnTitlePressed;
        AddressInput.PreviewKeyDown += OnAddressKeyDown;
        AddressInput.LostKeyboardFocus += (_, _) => HideAddress();
        SearchInput.PreviewKeyDown += OnSearchKeyDown;
        TrailList.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnTrailClicked));
        PlacesList.PreviewMouseLeftButtonUp += OnPlaceClicked;
        PlacesList.PreviewMouseDown += OnPlacePressed;
        PlacesList.PreviewMouseRightButtonDown += (_, arguments) => arguments.Handled = true;
        PlacesList.PreviewMouseRightButtonUp += OnPlaceRightClicked;
        _ = new PlacesDrop(PlacesList, () => Folder.Commands);
        PreviewKeyDown += OnKeyDown;
        FolderArea.PreviewMouseWheel += OnWheel;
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
        SetBounds(PrimaryScreen.WorkArea);
    }

    private void SetBounds(Rect bounds)
    {
        Left = bounds.Left;
        Top = bounds.Top;
        Width = bounds.Width;
        Height = bounds.Height;
    }

    private void ShowLayoutMenu()
    {
        string[] names = [T("Icons"), T("List"), T("Columns"), T("Gallery")];
        ShowMenuBelow(ViewButton, Enum.GetValues<FolderLayout>().Select((layout, index) => new MenuEntry(names[index], () => ChooseLayout(layout), Folder.Layout == layout ? T("Current") : $"Ctrl+{index + 1}")).ToList());
    }

    // The next folder opens in the same way.
    private void ChooseLayout(FolderLayout layout)
    {
        Folder.SetLayout(layout);
        services.FolderView.Save(services.FolderView.Load() with { Layout = layout });
    }

    private void ShowSortMenu()
    {
        var (current, isReversed) = ViewModel.Order;
        List<(string Text, FileSort Sort)> options = [(T("Name"), FileSort.Name), (T("Date modified"), FileSort.Modified), (T("Size"), FileSort.Size), (T("Type"), FileSort.Type)];
        if (ViewModel.CurrentPath == LocationPath.Recent) options.Insert(0, (T("Last used"), FileSort.Used));
        var entries = options.Select(option => new MenuEntry(option.Text, () => Folder.ChooseOrder(new FolderOrder(option.Sort, isReversed)), current == option.Sort ? T("Current") : "")).ToList();
        entries.Add(MenuEntry.Separator);
        entries.Add(new MenuEntry(T("Reverse order"), () => Folder.ChooseOrder(new FolderOrder(current, !isReversed)), isReversed ? T("Active", "feminine") : ""));
        entries.AddRange(Folder.Menu.CreateSizeEntries());
        entries.Add(MenuEntry.Separator);
        entries.AddRange(CreateGroupEntries());
        ShowMenuBelow(SortButton, entries);
    }

    private IEnumerable<MenuEntry> CreateGroupEntries()
    {
        (string Text, FileGrouping Grouping)[] options = [(T("No groups"), FileGrouping.None), (T("Group by type"), FileGrouping.Type), (T("Group by date"), FileGrouping.Modified), (T("Group by size"), FileGrouping.Size)];
        return options.Select(option => new MenuEntry(option.Text, () => SetGrouping(option.Grouping), ViewModel.Grouping == option.Grouping ? T("Current") : ""));
    }

    private void SetGrouping(FileGrouping grouping)
    {
        ViewModel.Grouping = grouping;
        services.FolderView.Save(services.FolderView.Load() with { Grouping = grouping });
    }

    private void ShowToolsMenu() => ShowMenuBelow(MoreButton, Folder.Menu.CreateTools(CreateTabEntries(), panels.CreateEntries(), ShowAddress, Folder.CreateSelectionEntries()));

    private void ShowMenuBelow(FrameworkElement anchor, IReadOnlyList<MenuEntry> entries) => ShowMenuAt(entries, anchor, new Point(0, anchor.ActualHeight));

    private void ShowMenu(IReadOnlyList<MenuEntry> entries, Point position) => ShowMenuAt(entries, Folder, position);

    private void ShowMenuAt(IReadOnlyList<MenuEntry> entries, FrameworkElement origin, Point position)
    {
        var point = origin.TranslatePoint(position, this);
        actions.ShowMenu(entries, new Point(Left + point.X, Top + point.Y));
    }

    private void ShowAddress()
    {
        AddressInput.Text = LocationPath.IsVirtual(ViewModel.CurrentPath) ? "" : ViewModel.CurrentPath;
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
        Folder.FocusItems();
        HideAddress();
        if (arguments.Key == Key.Enter) Folder.Commands.GoTo(address);
    }

    private void OnSearchKeyDown(object sender, KeyEventArgs arguments)
    {
        if (arguments.Key is not (Key.Enter or Key.Escape)) return;
        arguments.Handled = true;
        if (arguments.Key == Key.Enter)
        {
            ViewModel.SearchSubfolders();
            return;
        }
        ViewModel.Query = "";
        Folder.FocusItems();
    }

    private void OnTrailClicked(object sender, RoutedEventArgs arguments)
    {
        if ((arguments.OriginalSource as FrameworkElement)?.DataContext is BreadcrumbViewModel crumb) ViewModel.Visit(crumb.Path);
    }

    private void UpdatePlaces()
    {
        if (!ReferenceEquals(shownPlaces, ViewModel.Places))
        {
            shownPlaces = ViewModel.Places;
            var view = new ListCollectionView(shownPlaces.ToList());
            view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(PlaceViewModel.Section)));
            PlacesList.ItemsSource = view;
        }
        PlacesList.SelectedItem = ViewModel.CurrentPlace;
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
        if ((arguments.OriginalSource as FrameworkElement)?.DataContext is PlaceViewModel place) ViewModel.Visit(place.Place.Path);
    }

    private void OnPlacePressed(object sender, MouseButtonEventArgs arguments)
    {
        if (arguments.ChangedButton != MouseButton.Middle || (arguments.OriginalSource as FrameworkElement)?.DataContext is not PlaceViewModel place) return;
        arguments.Handled = true;
        Folder.Commands.OpenTab(place.Place.Path);
    }

    private void OnPlaceRightClicked(object sender, MouseButtonEventArgs arguments)
    {
        if ((arguments.OriginalSource as FrameworkElement)?.DataContext is not PlaceViewModel place) return;
        arguments.Handled = true;
        ShowMenuAt(Folder.Menu.CreateForPlace(place.Place), PlacesList, arguments.GetPosition(PlacesList));
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        var key = arguments.Key == Key.System ? arguments.SystemKey : arguments.Key;
        if (panels.IsTerminalFocused)
        {
            // The programs inside the terminal use the other keys.
            arguments.Handled = key == Key.F4 && panels.TryRun(Keyboard.Modifiers, key);
            return;
        }
        arguments.Handled = panels.TryRun(Keyboard.Modifiers, key) || RunTabKey(Keyboard.Modifiers, key) || RunZoomKey(Keyboard.Modifiers, key) || (!IsTyping && (RunWindowKey(Keyboard.Modifiers, key) || Folder.TryRun(Keyboard.Modifiers, key)));
    }

    private bool IsTyping => SearchInput.IsKeyboardFocusWithin || AddressInput.IsKeyboardFocusWithin;

    private bool RunTabKey(ModifierKeys modifiers, Key key)
    {
        const ModifierKeys both = ModifierKeys.Control | ModifierKeys.Shift;
        switch (key, modifiers)
        {
            case (Key.T, ModifierKeys.Control): AddTabInFront(); return true;
            case (Key.T, both): ReopenTab(); return true;
            case (Key.W, ModifierKeys.Control): CloseTab(tabs.Current!); return true;
            case (Key.W, both): Close(); return true;
            case (Key.Tab or Key.PageDown, ModifierKeys.Control): tabs.SelectNext(1); return true;
            case (Key.Tab, both) or (Key.PageUp, ModifierKeys.Control): tabs.SelectNext(-1); return true;
            default: return false;
        }
    }

    private bool RunZoomKey(ModifierKeys modifiers, Key key)
    {
        // In some keyboards the plus sign needs Shift.
        if (!modifiers.HasFlag(ModifierKeys.Control) || modifiers.HasFlag(ModifierKeys.Alt)) return false;
        switch (key)
        {
            case Key.OemPlus or Key.Add: zoom.Increase(); return true;
            case Key.OemMinus or Key.Subtract: zoom.Decrease(); return true;
            case Key.D0 or Key.NumPad0: zoom.Reset(); return true;
            default: return false;
        }
    }

    private void OnWheel(object sender, MouseWheelEventArgs arguments)
    {
        if (Keyboard.Modifiers != ModifierKeys.Control) return;
        arguments.Handled = true;
        if (arguments.Delta > 0) zoom.Increase();
        else zoom.Decrease();
    }

    private bool RunWindowKey(ModifierKeys modifiers, Key key)
    {
        switch (key, modifiers)
        {
            case (Key.F, ModifierKeys.Control): SearchInput.Focus(); return true;
            case (Key.L, ModifierKeys.Control): ShowAddress(); return true;
            case (>= Key.D1 and <= Key.D4, ModifierKeys.Control): ChooseLayout((FolderLayout)(key - Key.D1)); return true;
            default: return false;
        }
    }
}
