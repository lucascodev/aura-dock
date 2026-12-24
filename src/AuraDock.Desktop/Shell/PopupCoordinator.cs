using System.Windows;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Features.Launcher;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Desktop.Features.Panels.Calendar;
using AuraDock.Desktop.Features.Panels.Focus;
using AuraDock.Desktop.Features.Panels.Notifications;
using AuraDock.Desktop.Features.Panels.QuickSettings;
using AuraDock.Desktop.Features.ThemeEditing;
using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming.TopBar;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.AppUpdates;
using AuraDock.UseCases.Docking;
using AuraDock.UseCases.Launcher;
using AuraDock.UseCases.Notifications;
using AuraDock.UseCases.Shell;

namespace AuraDock.Desktop.Shell;

internal sealed class PopupCoordinator : IDisposable
{
    private readonly PopupHost host;
    private readonly FocusSession focus = new();
    private readonly MenuCatalog menus;
    private readonly IShellPanels nativePanels;
    private readonly QuickSettingsServices quickSettings;
    private readonly NotificationFeed notifications;
    private readonly ISystemActions system;
    private readonly LauncherLibrary library;
    private readonly PinToDock pin;
    private readonly IAppLauncher launcher;
    private readonly GlassRenderer glass;
    private readonly IconLoader icons;

    public PopupCoordinator(
        MenuCatalog menus,
        IShellPanels nativePanels,
        QuickSettingsServices quickSettings,
        NotificationFeed notifications,
        ISystemActions system,
        LauncherLibrary library,
        PinToDock pin,
        IAppLauncher launcher,
        GlassRenderer glass,
        IconLoader icons)
    {
        host = new PopupHost(glass);
        this.menus = menus;
        this.nativePanels = nativePanels;
        this.quickSettings = quickSettings;
        this.notifications = notifications;
        this.system = system;
        this.library = library;
        this.pin = pin;
        this.launcher = launcher;
        this.glass = glass;
        this.icons = icons;
        focus.Completed += () => ToastWindow.Show(T("Focus finished"), T("The time you set is over."), Theme);
    }

    public event Action<SettingsPage>? SettingsRequested;
    public event Action<OwnApp>? OwnAppRequested;

    public ShellTheme Theme { get; set; } = new();

    public void Close() => host.Close();

    public void ShowUpdate(AppRelease release, Action open) =>
        ToastWindow.Show(T($"Aura Dock {release.Version} available"), T("Click to see it and update."), Theme, open);

    public void Focus() => host.Focus();

    public void ShowSystemMenu(FrameworkElement anchor) => ShowMenu(PopupKind.SystemMenu, menus.GetSystemMenu(OpenSettings), PopupPlacement.Below(anchor));

    public void ShowWindowMenu(FrameworkElement anchor) => ShowMenu(PopupKind.WindowMenu, menus.GetWindowMenu(), PopupPlacement.Below(anchor));

    public void ShowHeaderMenu(AppWindow window, Point point, Action exclude) =>
        ShowMenuAt(menus.GetHeaderMenu(window, OpenSettings, exclude), point);

    public void ShowDockMenu(DockEntry? entry, FrameworkElement anchor, Action<ShellStyle> switchStyle, Action quit)
    {
        host.Close();
        ShowMenu(PopupKind.DockMenu, menus.GetDockMenu(entry, Theme.Style, OpenSettings, switchStyle, quit), PopupPlacement.BesideDock(anchor, Theme.Dock.Position), true);
    }

    public void ShowBarMenu(FrameworkElement anchor, Point point, Action<ShellStyle> switchStyle, Action quit)
    {
        host.Close();
        var place = Theme.HasPanel ? PopupPlacement.Above(anchor) : PopupPlacement.At(point);
        ShowMenu(PopupKind.DockMenu, menus.GetDockMenu(null, Theme.Style, OpenSettings, switchStyle, quit), place, Theme.HasPanel);
    }

    public void ShowMenuAt(IReadOnlyList<MenuEntry> entries, Point point)
    {
        host.Close();
        ShowMenu(PopupKind.FileMenu, entries, PopupPlacement.At(point));
    }

    public void ShowCalendar(FrameworkElement anchor)
    {
        if (!Theme.Panels.Enabled)
        {
            nativePanels.OpenNotifications();
            return;
        }
        host.Toggle(PopupKind.Calendar, () => CreateCalendar(), Theme, PlaceFromBar(anchor, Theme.TopBar.Clock == ClockPlacement.Center), Theme.HasPanel);
    }

    public void ShowQuickSettings(FrameworkElement anchor)
    {
        if (!Theme.Panels.Enabled)
        {
            nativePanels.OpenQuickSettings();
            return;
        }
        host.Toggle(
            PopupKind.QuickSettings,
            () => QuickSettingsPanel.Create(Theme, quickSettings, menus.GetPowerActions(), host.Close),
            Theme,
            PlaceFromBar(anchor),
            Theme.HasPanel);
    }

    public void ShowLauncher()
    {
        if (!Theme.Launcher.Enabled)
        {
            nativePanels.OpenStartMenu();
            return;
        }
        host.Toggle(PopupKind.Launcher, CreateLauncher, Theme, size => LauncherSurface.Place(size, Theme), true);
    }

    public void ShowSearch()
    {
        if (Theme.Launcher is { Enabled: true, ShowSearch: true }) ShowLauncher();
        else nativePanels.OpenSearch();
    }

    public void Dispose()
    {
        host.Close();
        icons.Dispose();
    }

    private Func<Size, Point> PlaceFromBar(FrameworkElement anchor, bool isCentered = false)
    {
        if (Theme.HasPanel) return PopupPlacement.Above(anchor);
        return isCentered ? PopupPlacement.CenteredBelow(anchor) : PopupPlacement.Below(anchor);
    }

    private void OpenSettings(SettingsPage page) => SettingsRequested?.Invoke(page);

    private void ShowMenu(PopupKind kind, IReadOnlyList<MenuEntry> entries, Func<Size, Point> place, bool opensUpward = false) =>
        host.Toggle(kind, () => MenuView.Create(entries, Theme, host.Close), Theme, place, opensUpward);

    private FrameworkElement CreateCalendar() => CalendarPanel.Create(
        Theme,
        focus,
        notifications,
        icons,
        OpenNotification,
        () => CloseThen(() => system.OpenSettings("privacy-notifications")));

    private void OpenNotification(AppNotification notification)
    {
        notifications.Remove([notification]);
        if (notification.AppTarget.Length > 0) CloseThen(() => launcher.Launch(DockEntry.ForTarget(notification.AppName, notification.AppTarget)));
    }

    public LauncherView CreateResults(SearchBox search, Action close)
    {
        var theme = Theme with { Launcher = Theme.Launcher with { ShowPower = false } };
        return new LauncherView(library, theme, icons, CreateLauncherActions(close), search);
    }

    private FrameworkElement CreateLauncher() =>
        LauncherSurface.Create(new LauncherView(library, Theme, icons, CreateLauncherActions(host.Close)), Theme, glass);

    private LauncherActions CreateLauncherActions(Action close)
    {
        void CloseThen(Action execute)
        {
            close();
            execute();
        }

        var powerActions = menus.GetPowerActions()
            .Select(action => (action.Text, (Action)(() => CloseThen(action.Execute))))
            .ToList();
        return new LauncherActions(
            app => CloseThen(() => OpenInstalledApp(app)),
            app => CloseThen(() => launcher.LaunchElevated(app.Target)),
            pin.Execute,
            app => pin.CanPin(app) && !pin.IsPinned(app),
            () => CloseThen(() => system.OpenSettings("appsfeatures")),
            powerActions);
    }

    private void OpenInstalledApp(InstalledApp app)
    {
        library.RegisterLaunch(app.Target);
        if (OwnApps.Find(app.Target) is { } own) OwnAppRequested?.Invoke(own);
        else launcher.Launch(DockEntry.ForTarget(app.Name, app.Target));
    }

    private void CloseThen(Action execute)
    {
        host.Close();
        execute();
    }
}
