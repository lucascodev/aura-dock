using System.ComponentModel;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.DesktopArea;
using AuraDock.Desktop.Features.Docking;
using AuraDock.Desktop.Features.Files.Transfers;
using AuraDock.Desktop.Features.Files;
using AuraDock.Desktop.Features.Panels.Notifications;
using AuraDock.Desktop.Features.Panels.Sound;
using AuraDock.Desktop.Features.Terminal;
using AuraDock.Desktop.Features.ThemeEditing;
using AuraDock.Desktop.Features.TopBar;
using AuraDock.Desktop.Features.Tray;
using AuraDock.Desktop.Features.Windowing.Headers;
using AuraDock.Desktop.Features.Windowing.Motion;
using AuraDock.Desktop.Features.Windowing.Overview;
using AuraDock.Desktop.Features.Windowing.Previews;
using AuraDock.Desktop.Features.Windowing.Snapping;
using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Input;
using AuraDock.Domain.Theming.Launcher;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.AppUpdates;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Common.Reliability;
using AuraDock.UseCases.Computer.Connectivity.Adapters;
using AuraDock.UseCases.Docking;
using AuraDock.UseCases.Files.Trash;
using AuraDock.UseCases.Launcher;
using AuraDock.UseCases.Shell;
using AuraDock.UseCases.Shortcuts;
using AuraDock.UseCases.Theming;
using AuraDock.UseCases.Windowing.Overview;
using AuraDock.UseCases.Windowing.Placement;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Desktop.Shell;

internal sealed class ShellController : IDisposable
{
    private readonly IThemeRepository themes;
    private readonly IDockEntryRepository dockEntries;
    private readonly IConfigurationWatcher configurationWatcher;
    private readonly IWindowMonitor windowMonitor;
    private readonly ITaskbar taskbar;
    private readonly OpenDockEntry openEntry;
    private readonly GetShellSnapshot getSnapshot;
    private readonly RunningApps runningApps;
    private readonly MinimizedWindows minimizedWindows;
    private readonly WindowPreviews previews;
    private readonly IShellShortcuts shortcuts;
    private readonly OverviewController overview;
    private readonly ClearDockSide clearDockSide;
    private readonly WindowPickerController picker;
    private readonly StyleSwitcher styles;
    private readonly ShowDesktop showDesktop;
    private readonly ActiveWindowCommands activeWindow;
    private readonly VolumeController volume;
    private readonly ISystemActions system;
    private readonly GlassRenderer glass;
    private readonly DockIconFactory icons;
    private readonly IActivityLog log;
    private readonly IScreenReservations reservations;

    private readonly DockWindow dock = new();
    private readonly TopBarWindow topBar = new();
    private readonly HotCornerWindow hotCorner = new();
    private readonly WindowMotionController windowMotion;
    private readonly WindowHeaderController windowHeaders;
    private readonly DesktopController desktop;
    private readonly ILaunchFocus launchFocus;
    private readonly TerminalController terminal;
    private readonly WallpaperController wallpapers;
    private readonly SnapController snapping;
    private readonly WindowPinning pinning;
    private readonly TrayController tray;
    private readonly PopupCoordinator popups;
    private readonly FilesController files;
    private readonly TransfersController transfers;
    private readonly SettingsController settings;
    private readonly SystemWindows systemWindows;
    private readonly LauncherLibrary library;
    private readonly ITrash trash;
    private readonly INetworkMonitor network;
    private readonly NotificationFeed notifications;
    private bool? isTrashEmpty;
    private bool isMovingWindow;
    private readonly DispatcherTimer secondTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly DispatcherTimer windowTimer = new() { Interval = TimeSpan.FromMilliseconds(120) };
    private readonly DispatcherTimer reloadTimer = new() { Interval = TimeSpan.FromMilliseconds(250) };

    private const int MaximumRenewals = 3;
    private int renewals;
    private ScreenMeasures? drawnScreen;
    private readonly DispatcherTimer clearanceTimer = new() { Interval = TimeSpan.FromMilliseconds(500) };

    private IScreenReservation? dockReservation;
    private IScreenReservation? topBarReservation;
    private ShellTheme chosenTheme = new();
    private ShellTheme theme = new();
    private IReadOnlyList<DockEntry> loadedEntries = [];
    private IReadOnlyList<DockEntry> entries = [];

    public ShellController(
        IThemeRepository themes,
        IDockEntryRepository dockEntries,
        IConfigurationWatcher configurationWatcher,
        IWindowMonitor windowMonitor,
        ITaskbar taskbar,
        WindowMotionController windowMotion,
        WindowHeaderController windowHeaders,
        DesktopController desktop,
        ILaunchFocus launchFocus,
        TerminalController terminal,
        WallpaperController wallpapers,
        SnapController snapping,
        WindowPinning pinning,
        TrayController tray,
        PopupCoordinator popups,
        FilesController files,
        TransfersController transfers,
        SettingsController settings,
        SystemWindows systemWindows,
        LauncherLibrary library,
        ITrash trash,
        INetworkMonitor network,
        NotificationFeed notifications,
        OpenDockEntry openEntry,
        GetShellSnapshot getSnapshot,
        RunningApps runningApps,
        MinimizedWindows minimizedWindows,
        WindowPreviews previews,
        IShellShortcuts shortcuts,
        OverviewController overview,
        ClearDockSide clearDockSide,
        WindowPickerController picker,
        StyleSwitcher styles,
        ShowDesktop showDesktop,
        ActiveWindowCommands activeWindow,
        VolumeController volume,
        ISystemActions system,
        GlassRenderer glass,
        DockIconFactory icons,
        IActivityLog log,
        IScreenReservations reservations)
    {
        this.themes = themes;
        this.dockEntries = dockEntries;
        this.configurationWatcher = configurationWatcher;
        this.windowMonitor = windowMonitor;
        this.taskbar = taskbar;
        this.openEntry = openEntry;
        this.getSnapshot = getSnapshot;
        this.runningApps = runningApps;
        this.minimizedWindows = minimizedWindows;
        this.previews = previews;
        this.shortcuts = shortcuts;
        this.overview = overview;
        this.clearDockSide = clearDockSide;
        this.picker = picker;
        this.styles = styles;
        this.showDesktop = showDesktop;
        this.activeWindow = activeWindow;
        this.volume = volume;
        this.system = system;
        this.glass = glass;
        this.icons = icons;
        this.log = log;
        this.reservations = reservations;
        this.windowMotion = windowMotion;
        this.windowHeaders = windowHeaders;
        this.desktop = desktop;
        this.launchFocus = launchFocus;
        this.terminal = terminal;
        this.wallpapers = wallpapers;
        this.snapping = snapping;
        this.pinning = pinning;
        this.tray = tray;
        this.popups = popups;
        this.files = files;
        this.transfers = transfers;
        this.settings = settings;
        this.systemWindows = systemWindows;
        this.library = library;
        this.trash = trash;
        this.network = network;
        this.notifications = notifications;
    }

    public void Start()
    {
        var dockHandle = PrepareWindow(dock);
        var topBarHandle = PrepareWindow(topBar);
        dockReservation = reservations.Create(dockHandle);
        topBarReservation = reservations.Create(topBarHandle);

        windowMotion.Attach(window => dock.Visibility == Visibility.Visible ? dock.GetIconBounds(window) : null, ReserveMinimized, windowHeaders.Draw);
        previews.Changed += window => dock.ShowPreview(window, previews.Find(window));
        shortcuts.Pressed += shortcut => dock.Dispatcher.BeginInvoke(() => Open(shortcut));
        dock.EntryClicked += OnEntryClicked;
        dock.EntryMiddleClicked += OnEntryMiddleClicked;
        dock.EntryScrolled += OnEntryScrolled;
        dock.MenuRequested += (entry, anchor) => popups.ShowDockMenu(entry, anchor, SwitchStyle, Application.Current.Shutdown);
        topBar.MenuRequested += (anchor, point) => popups.ShowBarMenu(anchor, point, SwitchStyle, Application.Current.Shutdown);
        topBar.DpiChanged += (_, _) => topBar.Dispatcher.BeginInvoke(DispatcherPriority.Background, FollowScreen);
        topBar.VolumeTurned += steps => volume.Turn(steps, theme);
        topBar.MuteRequested += () => volume.ToggleMute(theme);
        hotCorner.Reached += ToggleOverview;
        popups.OwnAppRequested += Open;
        picker.WindowChosen += Bring;
        popups.SettingsRequested += page => settings.Open(page, Preview);
        topBar.SystemMenuRequested += popups.ShowSystemMenu;
        topBar.WindowMenuRequested += popups.ShowWindowMenu;
        topBar.QuickSettingsRequested += popups.ShowQuickSettings;
        topBar.CalendarRequested += popups.ShowCalendar;
        topBar.SearchRequested += ShowLauncherSearch;
        topBar.ActivitiesRequested += ToggleOverview;
        topBar.DesktopRequested += showDesktop.Toggle;
        topBar.MouseEnter += (_, _) => dock.Hold(theme.HasPanel);
        topBar.MouseLeave += (_, _) => dock.Hold(false);
        dock.ShelfMoved += topBar.Slide;
        topBar.WindowCommandRequested += RunWindowCommand;
        systemWindows.SettingsRequested += page => settings.Open(page, Preview);
        systemWindows.FolderRequested += path => files.OpenFolder(path);
        desktop.ThemeEdited += EditTheme;
        terminal.FolderRequested += path => files.OpenFolder(path);
        terminal.SettingsRequested += systemWindows.ShowTerminalSettings;
        desktop.WallpapersRequested += systemWindows.ShowWallpapers;
        desktop.SettingsRequested += page => settings.Open(page, Preview);
        windowHeaders.CommandRequested += RunWindowCommand;
        windowHeaders.MenuRequested += (window, point) => popups.ShowHeaderMenu(window, point, () => EditTheme(current => current with { Header = current.Header.Exclude(window.ProcessName) }));

        glass.Refresh();
        Reload();
        topBar.Show();
        dock.Show();
        StackBar();
        tray.HideRequested += process => EditTheme(current => current with { TopBar = current.TopBar with { HiddenTrayApps = [.. current.TopBar.HiddenTrayApps, process] } });
        tray.Start(topBar.Tray);

        secondTimer.Tick += (_, _) => OnSecond();
        windowTimer.Tick += (_, _) => RunOnce(windowTimer, RefreshSnapshot);
        clearanceTimer.Tick += (_, _) => RunOnce(clearanceTimer, ClearSide);
        reloadTimer.Tick += (_, _) => RunOnce(reloadTimer, Reload);
        windowMonitor.Changed += OnWindowsChanged;
        windowMonitor.MoveStarted += YieldTopEdge;
        windowMonitor.MoveEnded += RecoverTopEdge;
        windowMonitor.Minimizing += windowMotion.OnMinimizing;
        configurationWatcher.Changed += OnConfigurationChanged;
        RegionalDisplay.Changed += topBar.UpdateClock;
        secondTimer.Start();
        wallpapers.Start();
        notifications.Changed += () => topBar.SetNotificationCount(notifications.Notifications.Count);
        _ = notifications.StartAsync();
    }

    public void ShowQuiet(bool isQuiet) => topBar.Dispatcher.BeginInvoke(() => topBar.SetQuiet(isQuiet));

    public void AnnounceUpdate(AppRelease release) => topBar.Dispatcher.BeginInvoke(() => popups.ShowUpdate(release, systemWindows.ShowOwnSettings));

    public void Dispose()
    {
        RegionalDisplay.Changed -= topBar.UpdateClock;
        secondTimer.Stop();
        notifications.Stop();
        windowTimer.Stop();
        reloadTimer.Stop();
        clearanceTimer.Stop();
        shortcuts.Dispose();
        popups.Dispose();
        wallpapers.Dispose();
        snapping.Dispose();
        windowHeaders.Dispose();
        desktop.Dispose();
        tray.Dispose();
        transfers.Dispose();
        windowMotion.Dispose();
        dockReservation?.Dispose();
        topBarReservation?.Dispose();
    }

    private static nint PrepareWindow(Window window)
    {
        var handle = new WindowInteropHelper(window).EnsureHandle();
        WindowPlatform.Surfaces.DisableActivation(handle);
        HwndSource.FromHwnd(handle)?.AddHook(RefuseActivation);
        return handle;
    }

    // Windows of the same program can still take the focus from each other with a click, whatever their style says.
    private static nint RefuseActivation(nint window, int message, nint first, nint second, ref bool isHandled)
    {
        const int mouseActivate = 0x0021;
        const nint withoutActivation = 3;
        if (message != mouseActivate) return 0;
        isHandled = true;
        return withoutActivation;
    }

    private void Reload()
    {
        loadedEntries = dockEntries.Load();
        Render(themes.Load());
    }

    private void Preview(ShellTheme edited) => Render(edited);

    // Everything is measured from the screen, so another scale or resolution draws all of it again.
    // A game in full screen may change the resolution only for itself, and the dock is hidden then.
    private void FollowScreen()
    {
        if (dock.Visibility != Visibility.Visible || drawnScreen is null || PrimaryScreen.Measures.IsSameScreen(drawnScreen)) return;
        overview.Close();
        picker.Close();
        Render(chosenTheme);
        CheckSpace();
        log.Log($"Screen changed: {drawnScreen.Bounds.Width}x{drawnScreen.Bounds.Height}, {drawnScreen.Scale:P0}");
    }

    private void Render(ShellTheme newTheme)
    {
        drawnScreen = PrimaryScreen.Measures;
        popups.Close();
        chosenTheme = newTheme;
        theme = FitDock(getSnapshot.Execute(entries).OpenWindows);
        popups.Theme = theme;
        shortcuts.Apply(ActiveShortcuts.Get(theme));
        systemWindows.Theme = theme;
        terminal.Theme = theme;
        entries = GetEntries();
        taskbar.Hide();
        topBar.Apply(theme);
        hotCorner.Apply(theme);
        tray.Apply(theme.TopBar);
        transfers.Apply(theme);
        dock.Apply(theme, entries, icons);
        windowMotion.Apply(theme);
        snapping.Apply(theme);
        windowHeaders.Apply(theme);
        if (dock.IsLoaded) StackBar();
        ReserveScreen();
        PaintGlass();
        desktop.Apply(theme);
        OpenWindows.Apply(theme);
        RefreshSnapshot();
    }

    private ShellTheme FitDock(IReadOnlyList<AppWindow> windows)
    {
        var panel = DockPlacement.GetGlassRegion(chosenTheme);
        var scale = PrimaryScreen.Scale;
        return chosenTheme.WithFittedDock(PanelContact.IsTouched(windows, new ScreenRect(panel.X * scale, panel.Y * scale, panel.Width * scale, panel.Height * scale)));
    }

    private void FollowWindows(IReadOnlyList<AppWindow> windows)
    {
        var fitted = FitDock(windows);
        if (fitted.Dock == theme.Dock) return;
        theme = fitted;
        popups.Theme = theme;
        dock.Fit(theme);
        topBar.Fit(theme);
        PaintGlass();
    }

    // An owned window always stays in front of its owner, and the end of the panel is drawn over the dock.
    private void StackBar()
    {
        topBar.Owner = theme.HasPanel ? dock : null;
        KeepBarOverPanel();
    }

    private IReadOnlyList<DockEntry> GetEntries()
    {
        var pinned = FilterEntries(loadedEntries);
        var composed = DockEntryList.Compose(pinned, theme.Dock.ShowRunningApps ? runningApps.Entries : [], theme.Dock.ShowMinimizedWindows ? minimizedWindows.Entries : []);
        if (theme.Dock.LauncherAtEnd) return DockEntryList.MoveLauncherToEnd(composed);
        return theme.HasPanel ? DockEntryList.MoveLauncherToStart(composed) : composed;
    }

    private void ReserveMinimized(AppWindow window)
    {
        if (minimizedWindows.Reserve(window)) RefreshEntries();
    }

    private void RefreshOpenWindows(IReadOnlyList<AppWindow> windows)
    {
        var hasNewApps = runningApps.Update(windows);
        var hasNewMinimized = minimizedWindows.Update(windows);
        if (hasNewApps || hasNewMinimized) RefreshEntries();
    }

    private void RefreshEntries()
    {
        var current = GetEntries();
        if (current.SequenceEqual(entries)) return;
        entries = current;
        dock.SetEntries(entries, icons);
        dock.Update(getSnapshot.Execute(entries));
    }

    private IReadOnlyList<DockEntry> FilterEntries(IReadOnlyList<DockEntry> loaded)
    {
        if (theme.Dock.ShowRecycleBin) return loaded;
        var visible = loaded.Where(entry => entry.Kind != DockEntryKind.RecycleBin).ToList();
        while (visible.Count > 0 && visible[^1].IsSeparator) visible.RemoveAt(visible.Count - 1);
        return visible;
    }

    private void ReserveScreen()
    {
        var scale = PrimaryScreen.Scale;
        windowMotion.Scale = scale;
        snapping.Scale = scale;
        topBarReservation?.Reserve(ScreenEdge.Top, ToPixels(theme.BarRoom, scale));

        var edge = theme.Dock.Position switch
        {
            DockPosition.Left => ScreenEdge.Left,
            DockPosition.Right => ScreenEdge.Right,
            _ => ScreenEdge.Bottom
        };
        taskbar.FreeSpace();
        taskbar.Hide();
        if (dockReservation?.Reserve(edge, ToPixels(DockPlacement.GetReservedThickness(theme), scale)) == true) CheckSpace();
    }

    private void CheckSpace()
    {
        renewals = 0;
        clearanceTimer.Stop();
        clearanceTimer.Start();
    }

    // The windows get a moment to follow the new free area by themselves.
    private void ClearSide()
    {
        if (dockReservation is null || topBarReservation is null) return;
        var isBarHonored = topBarReservation.IsHonored(out _);
        var isDockHonored = dockReservation.IsHonored(out var freeArea);
        var isHonored = isBarHonored && isDockHonored;
        if (!isHonored && renewals < MaximumRenewals)
        {
            renewals++;
            if (!isBarHonored) topBarReservation.Renew();
            if (!isDockHonored) dockReservation.Renew();
            clearanceTimer.Start();
            return;
        }
        var screen = PrimaryScreen.Measures;
        var thickness = ToPixels(DockPlacement.GetReservedThickness(theme), screen.Scale);
        clearDockSide.Execute(getSnapshot.Execute(entries).OpenWindows, theme.Dock.Position, thickness, screen.Bounds.Width, screen.Bounds.Height);
        log.Log($"Space of the dock: {theme.Dock.Position}, {thickness} px requested, free area {freeArea}, {(isHonored ? "right" : "Windows did not comply")} after {renewals} more attempts");
    }

    private void PaintGlass()
    {
        dock.SetGlass(glass.CreateBrush(DockPlacement.GetGlassRegion(theme), theme.Dock.Blur));
        topBar.ApplyBackground(glass);
        desktop.PaintGlass();
    }

    private void RefreshSnapshot()
    {
        var snapshot = getSnapshot.Execute(entries);
        RefreshOpenWindows(snapshot.OpenWindows);
        FollowWindows(snapshot.OpenWindows);
        dock.Update(snapshot);
        topBar.Update(snapshot);
        windowMotion.Remember(snapshot.OpenWindows);
        ReleaseStuckWindows(snapshot.OpenWindows);
        windowHeaders.Refresh();
        launchFocus.Check();
        desktop.KeepInPlace(snapshot.IsFullscreen);
        KeepBarsAboveDesktop();

        var visibility = snapshot.IsFullscreen ? Visibility.Hidden : Visibility.Visible;
        if (!dock.IsLoaded || dock.Visibility == visibility) return;
        if (snapshot.IsFullscreen) log.Log($"Dock hidden: {snapshot.ActiveWindow?.ProcessName} in full screen");
        dock.Visibility = visibility;
        topBar.Visibility = visibility;
        hotCorner.Suspend(snapshot.IsFullscreen);
    }

    private void ReleaseStuckWindows(IReadOnlyList<AppWindow> windows)
    {
        foreach (var window in pinning.ReleaseStuck(windows, theme.Header.UnpinnedApps)) log.Log($"{window.ProcessName} was stuck on top and was released");
    }

    private void OnSecond()
    {
        taskbar.Hide();
        topBar.UpdateClock();
        // An app that closes while being dragged never tells that the move ended.
        if (isMovingWindow && !WindowPlatform.Pointer.IsPressed) RecoverTopEdge();
        if (!isMovingWindow) topBar.RestorePosition();
        dock.RestorePosition();
        RefreshSnapshot();
        FollowScreen();
        if (glass.Refresh()) PaintGlass();
        RefreshTrash();
        topBar.SetNetwork(network.GetStatus().Kind);
    }

    private void RefreshTrash()
    {
        var isEmpty = trash.GetSummary().IsEmpty;
        if (isEmpty == isTrashEmpty) return;
        isTrashEmpty = isEmpty;
        dock.Apply(theme, entries, icons);
    }

    private void OnEntryClicked(DockEntry entry)
    {
        if (entry.Kind == DockEntryKind.StartMenu)
        {
            ToggleLauncher();
            return;
        }

        overview.Close();
        popups.Close();
        if (theme.Mouse.ClickMinimizes && MinimizeActive(entry)) return;
        if (ShowManyWindows(entry)) return;
        picker.Close();
        if (entry.Kind == DockEntryKind.Files)
        {
            if (files.Open(theme)) dock.PlayLaunch(entry);
            return;
        }

        if (entry.Kind == DockEntryKind.Terminal)
        {
            if (terminal.Open()) dock.PlayLaunch(entry);
            return;
        }

        if (entry.Kind == DockEntryKind.Settings)
        {
            systemWindows.ShowPreferences();
            return;
        }

        if (entry.Kind == DockEntryKind.RecycleBin)
        {
            systemWindows.ShowTrash();
            return;
        }

        if (openEntry.FindWindow(entry) is { } window) Bring(window);
        // A window that closed in the meantime must not start its app again.
        else if (entry.Kind != DockEntryKind.MinimizedWindow) OpenApp(entry);
    }

    private void OpenApp(DockEntry entry)
    {
        if (entry.Own is { } own) Open(own);
        else Launch(entry, () => openEntry.OpenNew(entry));
    }

    private void Launch(DockEntry entry, Action open)
    {
        try
        {
            open();
            dock.PlayLaunch(entry);
            library.RegisterLaunch(entry.Target);
        }
        catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
        {
            log.Log($"Failed to open {entry.Name}: {exception.Message}");
        }
    }

    // Returns false when the window in use is not the only one of the app.
    private bool MinimizeActive(DockEntry entry)
    {
        if (entry.Kind is not (DockEntryKind.App or DockEntryKind.Files) || FindWindows(entry) is not [{ IsMinimized: false } window]) return false;
        if (window.Handle != GetActiveHandle()) return false;
        windowMotion.Minimize(window);
        return true;
    }

    private void OnEntryMiddleClicked(DockEntry entry)
    {
        popups.Close();
        switch (theme.Mouse.MiddleClick)
        {
            case DockMiddleClick.NewWindow: OpenNewWindow(entry); break;
            case DockMiddleClick.Minimize: ForWindows(entry, window => !window.IsMinimized, windowMotion.Minimize); break;
            case DockMiddleClick.Close: ForWindows(entry, _ => true, windowMotion.Close); break;
        }
    }

    private void OpenNewWindow(DockEntry entry)
    {
        switch (entry.Kind)
        {
            case DockEntryKind.Files: files.OpenNew(theme); break;
            case DockEntryKind.Terminal: terminal.OpenNew(); break;
            case DockEntryKind.App: OpenApp(entry); break;
        }
    }

    private void ForWindows(DockEntry entry, Func<AppWindow, bool> applies, Action<AppWindow> execute)
    {
        if (entry.Kind is not (DockEntryKind.App or DockEntryKind.Files)) return;
        foreach (var window in FindWindows(entry).Where(applies)) execute(window);
    }

    private void OnEntryScrolled(DockEntry entry, int steps)
    {
        switch (theme.Mouse.DockWheel)
        {
            case DockWheel.Volume: volume.Turn(steps, theme); break;
            case DockWheel.SwitchWindows when entry.Kind is DockEntryKind.App or DockEntryKind.Files:
                var open = FindWindows(entry);
                // Away from the person goes back, as in a list.
                if (open.Count > 0) Bring(WindowCycle.GetNeighbor(open, GetActiveHandle(), -Math.Sign(steps)));
                break;
        }
    }

    private nint GetActiveHandle() => getSnapshot.Execute(entries).ActiveWindow?.Handle ?? 0;

    // Returns false when there is nothing to choose from.
    private bool ShowManyWindows(DockEntry entry)
    {
        if (entry.Kind is not (DockEntryKind.App or DockEntryKind.Files)) return false;
        var open = FindWindows(entry);
        if (open.Count < 2) return false;
        if (theme.Dock.ManyWindows == ManyWindowsAction.Cycle) Bring(WindowCycle.GetNext(open, GetActiveHandle()));
        else picker.Toggle(entry, () => FindWindows(entry).OrderBy(window => window.Handle).ToList(), dock.GetIcon(entry), theme, snapping.Scale);
        return true;
    }

    // The window of the transfers also belongs to Files, but is not a folder to choose.
    private IReadOnlyList<AppWindow> FindWindows(DockEntry entry)
    {
        var open = openEntry.FindWindows(entry);
        return entry.Kind == DockEntryKind.Files ? open.Where(window => files.Handles.Contains(window.Handle)).ToList() : open;
    }

    private void Bring(AppWindow window) => windowMotion.Bring(window);

    private void RunWindowCommand(AppWindow window, WindowCommand command)
    {
        popups.Close();
        switch (command)
        {
            case WindowCommand.Close: windowMotion.Close(window); break;
            case WindowCommand.Minimize: windowMotion.Minimize(window); break;
            case WindowCommand.ToggleMaximize: windowMotion.ToggleMaximize(window); break;
        }
    }

    private void EditTheme(Func<ShellTheme, ShellTheme> change)
    {
        var edited = change(themes.Load());
        themes.Save(edited);
        Render(edited);
    }

    private void SwitchStyle(ShellStyle style) => EditTheme(current => styles.Switch(current, style));

    private void ToggleOverview()
    {
        overview.Toggle(theme, snapping.Scale);
        KeepDockAbovePopups();
        WindowPlatform.Surfaces.RaiseToTop(new WindowInteropHelper(topBar).Handle);
        overview.Focus();
    }

    private void ToggleLauncher()
    {
        overview.Close();
        picker.Close();
        popups.ShowLauncher();
        KeepDockAbovePopups();
        popups.Focus();
    }

    private void Open(OwnApp app)
    {
        switch (app)
        {
            case OwnApp.Terminal: terminal.Open(); break;
            case OwnApp.TaskManager: systemWindows.ShowTaskManager(); break;
            case OwnApp.Files: files.Open(theme); break;
            case OwnApp.Settings: systemWindows.ShowPreferences(); break;
            case OwnApp.DockSettings: settings.Open(SettingsPage.Theme, Preview); break;
            case OwnApp.Wallpapers: systemWindows.ShowWallpapers(); break;
            case OwnApp.Trash: systemWindows.ShowTrash(); break;
            case OwnApp.About: systemWindows.ShowAbout(); break;
            case OwnApp.Welcome: systemWindows.ShowWelcome(); break;
        }
    }

    private void Open(ShellShortcut shortcut)
    {
        switch (shortcut)
        {
            case ShellShortcut.Launcher when theme.Shortcuts.WindowsKeyOpens == LauncherTarget.Overview: ToggleOverview(); return;
            case ShellShortcut.Launcher or ShellShortcut.Apps: ToggleLauncher(); return;
            case ShellShortcut.Overview: ToggleOverview(); return;
            case ShellShortcut.Search: ShowLauncherSearch(); return;
            case ShellShortcut.QuickSettings: popups.ShowQuickSettings(topBar.QuickSettingsAnchor); return;
            case ShellShortcut.Notifications: popups.ShowCalendar(topBar.ClockAnchor); return;
        }

        overview.Close();
        picker.Close();
        popups.Close();
        switch (shortcut)
        {
            case ShellShortcut.Files: files.OpenNew(theme); break;
            case ShellShortcut.Settings: systemWindows.ShowPreferences(); break;
            case ShellShortcut.TaskManager: systemWindows.ShowTaskManager(); break;
            case ShellShortcut.Terminal: terminal.OpenNew(); break;
            case ShellShortcut.Minimize: activeWindow.Minimize(); break;
            case ShellShortcut.HideApp: activeWindow.HideApp(); break;
            case ShellShortcut.ToggleMaximize: activeWindow.ToggleMaximize(); break;
            case ShellShortcut.QuitApp: activeWindow.QuitApp(); break;
            case ShellShortcut.ToggleDock: EditTheme(current => current with { Dock = current.Dock with { AutoHide = !current.Dock.AutoHide } }); break;
            case ShellShortcut.Lock: system.Lock(); break;
            case ShellShortcut.ScreenCapture: system.OpenScreenCapture(); break;
            case >= ShellShortcut.DockApp1 and <= ShellShortcut.DockApp9: OpenByNumber(shortcut - ShellShortcut.DockApp1 + 1); break;
        }
    }

    private void OpenByNumber(int position)
    {
        if (DockEntryList.FindApp(entries, position) is { } entry) OnEntryClicked(entry);
    }

    private void ShowLauncherSearch()
    {
        popups.ShowSearch();
        KeepDockAbovePopups();
        popups.Focus();
    }

    private void KeepBarsAboveDesktop()
    {
        if (desktop.Handle != 0)
        {
            if (!isMovingWindow) WindowPlatform.Surfaces.KeepAbove(new WindowInteropHelper(topBar).Handle, desktop.Handle);
            WindowPlatform.Surfaces.KeepAbove(new WindowInteropHelper(dock).Handle, desktop.Handle);
        }
        KeepBarOverPanel();
    }

    // Raising the dock leaves behind the bar that is drawn over it, even though the bar belongs to it.
    private void KeepBarOverPanel()
    {
        if (theme.HasPanel) WindowPlatform.Surfaces.KeepAbove(new WindowInteropHelper(topBar).Handle, new WindowInteropHelper(dock).Handle);
    }

    // Without our own bar, Windows drops its snap layouts from the top edge while a window is dragged, right where the top bar is.
    private void YieldTopEdge(nint moved)
    {
        windowHeaders.BeginMove(moved, !snapping.IsEnabled);
        isMovingWindow = true;
        if (snapping.IsEnabled)
        {
            snapping.Begin(moved);
            return;
        }
        if (!theme.HasPanel) desktop.PlaceInFront(new WindowInteropHelper(topBar).Handle);
    }

    private void RecoverTopEdge()
    {
        if (!isMovingWindow) return;
        isMovingWindow = false;
        snapping.End();
        windowHeaders.EndMove();
        WindowPlatform.Surfaces.RaiseToTop(new WindowInteropHelper(topBar).Handle);
    }

    private void KeepDockAbovePopups()
    {
        dock.Topmost = false;
        dock.Topmost = true;
        KeepBarOverPanel();
    }

    private void OnWindowsChanged()
    {
        if (!windowTimer.IsEnabled) windowTimer.Start();
    }

    private void OnConfigurationChanged() => dock.Dispatcher.BeginInvoke(() =>
    {
        reloadTimer.Stop();
        reloadTimer.Start();
    });

    private static void RunOnce(DispatcherTimer timer, Action action)
    {
        timer.Stop();
        action();
    }

    private static int ToPixels(double length, double scale) => (int)Math.Ceiling(length * scale);
}
