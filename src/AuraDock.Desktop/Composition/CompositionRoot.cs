using System.IO;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.DesktopArea.Widgets;
using AuraDock.Desktop.Features.DesktopArea;
using AuraDock.Desktop.Features.Docking;
using AuraDock.Desktop.Features.Files.Transfers;
using AuraDock.Desktop.Features.Files;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Desktop.Features.Panels.Notifications;
using AuraDock.Desktop.Features.Panels.QuickSettings;
using AuraDock.Desktop.Features.Panels.Sound;
using AuraDock.Desktop.Features.Preferences.OwnSettings;
using AuraDock.Desktop.Features.Preferences;
using AuraDock.Desktop.Features.Terminal;
using AuraDock.Desktop.Features.ThemeEditing;
using AuraDock.Desktop.Features.Welcome;
using AuraDock.Desktop.Features.Tray;
using AuraDock.Desktop.Features.Windowing.Headers;
using AuraDock.Desktop.Features.Windowing.Motion;
using AuraDock.Desktop.Features.Windowing.Overview;
using AuraDock.Desktop.Features.Windowing.Previews;
using AuraDock.Desktop.Features.Windowing.Snapping;
using AuraDock.Desktop.Shell;
using AuraDock.Domain.Common.Languages;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Computer.Appearance;
using AuraDock.Infrastructure.DesktopArea;
using AuraDock.Infrastructure.Docking;
using AuraDock.Infrastructure.Files.Browsing;
using AuraDock.Infrastructure.Files.Details;
using AuraDock.Infrastructure.Files.Drives;
using AuraDock.Infrastructure.Files.Progress;
using AuraDock.Infrastructure.Files.Recent;
using AuraDock.Infrastructure.Files.Tags;
using AuraDock.Infrastructure.Files.Templates;
using AuraDock.Infrastructure.Files.Transfer;
using AuraDock.Infrastructure.Icons;
using AuraDock.Infrastructure.Languages;
using AuraDock.Infrastructure.Launcher;
using AuraDock.Infrastructure.Media;
using AuraDock.Infrastructure.Notifications;
using AuraDock.Infrastructure.Shell;
using AuraDock.Infrastructure.Shortcuts;
using AuraDock.Infrastructure.Tasks;
using AuraDock.Infrastructure.Terminal;
using AuraDock.Infrastructure.Theming;
using AuraDock.Infrastructure.Tray;
using AuraDock.Infrastructure.Wallpapers;
using AuraDock.Infrastructure.Welcome;
using AuraDock.Infrastructure.Windowing.Catalog;
using AuraDock.Infrastructure.Windowing.Headers;
using AuraDock.Infrastructure.Windowing.Motion;
using AuraDock.Infrastructure.Windowing.Placement;
using AuraDock.Infrastructure.Windowing.Pointing;
using AuraDock.Infrastructure.Windowing.Previews;
using AuraDock.Infrastructure.Windowing.Snapping;
using AuraDock.Infrastructure.Windowing.Surfaces;
using AuraDock.UseCases.Computer.Sound;
using AuraDock.UseCases.Docking;
using AuraDock.UseCases.Files.Changes;
using AuraDock.UseCases.Files.Renaming;
using AuraDock.UseCases.Launcher;
using AuraDock.UseCases.Notifications.Quiet;
using AuraDock.UseCases.Notifications;
using AuraDock.UseCases.Shell;
using AuraDock.UseCases.Terminal.Commands;
using AuraDock.UseCases.Terminal.Options;
using AuraDock.UseCases.Terminal.Plugins;
using AuraDock.UseCases.Theming;
using AuraDock.UseCases.Wallpapers;
using AuraDock.UseCases.Welcome;
using AuraDock.UseCases.Windowing.Overview;
using AuraDock.UseCases.Windowing.Placement;
using AuraDock.UseCases.Windowing.Snapping;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Desktop.Composition;

internal sealed class CompositionRoot : IDisposable
{
    private readonly ConfigurationWatcher configurationWatcher;
    private readonly WindowMonitor windowMonitor = new();
    private readonly NativeDesktop nativeDesktop = new();
    private readonly NativeSnapBar nativeSnapBar;
    private readonly BackgroundServices background;
    private readonly TransferMonitor transfers;
    private readonly WelcomeOpening welcome;
    private readonly SystemWindows systemWindows;

    public CompositionRoot(ConfigurationFolder folder, LanguageServices language)
    {
        Folder = folder;
        Taskbar = new Taskbar(Folder);
        configurationWatcher = new ConfigurationWatcher(Folder);

        nativeSnapBar = new NativeSnapBar(Folder);
        transfers = new TransferMonitor(Folder.Log);
        WindowPlatform.Attach(new WindowSurfaces(), new Pointer(), new ScreenMeter());
        var core = new CoreServices(Folder);
        background = new BackgroundServices(core);
        var windows = core.Windows;
        var system = core.System;
        var startApps = core.StartApps;
        var trash = core.Trash;
        var launcher = new AppLauncher(core.LaunchFocus);
        var notifications = new NotificationFeed(new NotificationInbox(new WindowsNotificationSource(Folder.Log), new JsonDismissedNotificationRepository(Folder)));
        var previews = new WindowPreviews();
        var artworks = new IconArtworkSource(new ShellIconSource());
        var glass = new GlassRenderer(new DesktopWallpaper());
        var icons = new DockIconFactory(artworks, trash, previews);
        var iconLoader = new IconLoader(artworks);
        var themes = new JsonThemeRepository(Folder);
        var styles = new StyleSwitcher(new JsonStyleRepository(Folder));
        var dockEntries = new JsonDockEntryRepository(Folder, startApps, new OwnEntryNames(new LanguageCatalog()));
        var library = new LauncherLibrary(new AppsWithOwn(startApps), new JsonLauncherStateRepository(Folder));
        var pin = new PinToDock(dockEntries, startApps);
        var wallpapers = new WallpaperRotation(new WallpaperLibrary(Folder), core.Wallpaper, new JsonWallpaperSettingsRepository(Folder), TimeProvider.System);
        var terminalServices = new TerminalServices(
            new ShellLauncher(AppContext.BaseDirectory),
            new TerminalPreferences(new JsonTerminalSettingsRepository(Folder)),
            new CommandHistory(new JsonCommandHistoryStore(Folder)),
            new KnownCommands(new ProgramCatalog()),
            new GitStatusReader(),
            TimeProvider.System);
        var preferences = PreferencesModule.Create(core, background, terminalServices, wallpapers, language);
        welcome = new WelcomeOpening(new JsonWelcomeRepository(Folder), AppVersion.Current);
        var welcomeServices = new WelcomeServices(welcome, new ReleaseNotesReader(new EmbeddedChangelog(Translator.Culture), AppVersion.Current), preferences.Startup, background.Updates.Notice, system, AppVersion.Current);
        var windowMotion = new WindowMotionController(windows, new WindowCommands(), previews, core.Thumbnails, new ScreenPictures(), new NativeMinimizeAnimation());
        systemWindows = new SystemWindows(new ProcessCatalog(windows, core.Titles), CoreServices.CreateLoadSources(), core.Machine, system, trash, iconLoader, preferences, welcomeServices, windowMotion);
        var pinning = new WindowPinning(new WindowLayers());
        var menus = new MenuCatalog(system, windows, windowMotion, pinning, pin, launcher, library, systemWindows);
        var quickSettings = new QuickSettingsServices(core.Network, core.Radios, core.Volume, core.Brightness, new ColorModeControl(), new MediaControl(), system, background.DoNotDisturb, background.Colors);
        var popups = new PopupCoordinator(menus, core.Panels, quickSettings, notifications, system, library, pin, launcher, glass, iconLoader);
        var terminal = new TerminalController(terminalServices, popups, system, windowMotion);
        var filesServices = CreateFilesServices(core, Folder);
        var files = new FilesController(filesServices, themes, iconLoader, popups, terminal, windowMotion);
        var widgets = new WidgetServices(new JsonWidgetRepository(Folder), new MediaControl(), CoreServices.CreateLoadSources(), glass, systemWindows.ShowTaskManager);
        var placement = new WindowPlacement();
        Shell = new ShellController(
            themes,
            dockEntries,
            configurationWatcher,
            windowMonitor,
            Taskbar,
            windowMotion,
            new WindowHeaderController(new WindowHeaders(Folder.Log), new WindowHeaderMonitor(), windows),
            new DesktopController(nativeDesktop, new FolderWatcher(), new JsonDesktopLayoutRepository(Folder), system, filesServices, files, iconLoader, widgets),
            core.LaunchFocus,
            terminal,
            new WallpaperController(wallpapers, Folder.Log),
            new SnapController(placement, nativeSnapBar, new JointResize(new GetOverviewWindows(windows), placement)),
            pinning,
            new TrayController(new TrayIcons(Folder.Log)),
            popups,
            files,
            new TransfersController(transfers),
            new SettingsController(themes, styles, dockEntries, startApps, pin, icons, iconLoader, windowMotion),
            systemWindows,
            library,
            trash,
            core.Network,
            notifications,
            new OpenDockEntry(windows, launcher),
            new GetShellSnapshot(windows, core.Titles),
            new RunningApps(core.Titles, TimeProvider.System),
            new MinimizedWindows(TimeProvider.System, window => previews.Find(window) is not null),
            previews,
            new ShellShortcuts(Folder.Log),
            new OverviewController(new GetOverviewWindows(windows), windows, windowMotion, popups, glass, iconLoader, core.Thumbnails),
            new ClearDockSide(placement),
            new WindowPickerController(windowMotion, iconLoader, previews, core.Thumbnails),
            styles,
            new ShowDesktop(windows, new WindowCommands()),
            new ActiveWindowCommands(windows, windowMotion, Path.GetFileNameWithoutExtension(Environment.ProcessPath) ?? ""),
            new VolumeController(new VolumeWheel(core.Volume)),
            system,
            glass,
            icons,
            Folder,
            new ScreenReservations());
    }

    public ConfigurationFolder Folder { get; }
    private Taskbar Taskbar { get; }
    public ShellController Shell { get; }

    public void Start()
    {
        background.StartRegion();
        Shell.Start();
        PreferenceGuard.Report = Folder.Log;
        background.Start(Shell.ShowQuiet, Shell.AnnounceUpdate);
        // After the dock is drawn, so that the welcome does not open over an empty screen.
        if (welcome.IsDue) Dispatcher.CurrentDispatcher.BeginInvoke(systemWindows.ShowWelcome, DispatcherPriority.ApplicationIdle);
    }

    // Also runs when the app is ending because of an error.
    public void RestoreWindowsShell()
    {
        Taskbar.RestoreSpace();
        Taskbar.Show();
        nativeDesktop.ShowIcons();
        nativeSnapBar.Restore();
        transfers.Stop();
    }

    public void Dispose()
    {
        configurationWatcher.Dispose();
        background.Dispose();
        windowMonitor.Dispose();
        Shell.Dispose();
        RestoreWindowsShell();
    }

    private static FilesServices CreateFilesServices(CoreServices core, ConfigurationFolder folder)
    {
        var history = new FileHistory();
        var system = new LocalFileSystem(new DriveCatalog(), core.Neighborhood, new LinuxDistributionCatalog(), new TaggedItems(core.Tags), new RecentFiles(), core.LaunchFocus);
        var changes = new ChangeFiles(system, core.Transfer, core.Trash, history);
        return new FilesServices(system, core.Transfer, new FileTools(), new DriveTools(), new DiskSpace(), changes, new RenameFiles(new TaggedRenamer(new FileRenamer(), core.Tags), history), history, new JsonFolderViewRepository(folder), core.Tags, new TemplateFolder(), core.Neighborhood);
    }
}
