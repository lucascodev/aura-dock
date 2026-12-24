using System.Windows;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.DesktopArea.Widgets;
using AuraDock.Desktop.Features.Files;
using AuraDock.Desktop.Features.ThemeEditing;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.DesktopArea;
using AuraDock.UseCases.Files.Browsing;
using AuraDock.UseCases.Shell;

namespace AuraDock.Desktop.Features.DesktopArea;

internal sealed class DesktopController : IDisposable
{
    private readonly INativeDesktop nativeDesktop;
    private readonly IFolderWatcher watcher;
    private readonly IDesktopLayoutRepository layouts;
    private readonly ISystemActions system;
    private readonly FilesServices services;
    private readonly FilesController files;
    private readonly IconLoader icons;
    private readonly WidgetServices widgets;
    private readonly ReadDesktop readDesktop;
    private readonly DispatcherTimer refreshTimer = new() { Interval = TimeSpan.FromMilliseconds(300) };
    private DesktopWindow? window;
    private DesktopViewModel? viewModel;
    private ShellTheme theme = new();
    private Rect area;

    public DesktopController(INativeDesktop nativeDesktop, IFolderWatcher watcher, IDesktopLayoutRepository layouts, ISystemActions system, FilesServices services, FilesController files, IconLoader icons, WidgetServices widgets)
    {
        this.nativeDesktop = nativeDesktop;
        this.watcher = watcher;
        this.layouts = layouts;
        this.system = system;
        this.services = services;
        this.files = files;
        this.icons = icons;
        this.widgets = widgets;
        readDesktop = new ReadDesktop(services.Files, new BrowseFolder(services.Files));
        watcher.Changed += () => refreshTimer.Dispatcher.BeginInvoke(RestartRefresh);
        services.Tags.Changed += () => refreshTimer.Dispatcher.BeginInvoke(() => viewModel?.UpdateTags());
        refreshTimer.Tick += (_, _) =>
        {
            refreshTimer.Stop();
            viewModel?.Refresh();
        };
    }

    public event Action<Func<ShellTheme, ShellTheme>>? ThemeEdited;
    public event Action<SettingsPage>? SettingsRequested;
    public event Action? WallpapersRequested;

    public nint Handle => window?.Handle ?? 0;

    // Behind every app, but still in front of the desktop.
    public void PlaceInFront(nint other)
    {
        if (window is null) nativeDesktop.KeepBehindApps(other);
        else WindowPlatform.Surfaces.OrderAbove(other, window.Handle);
    }

    public void Apply(ShellTheme newTheme)
    {
        theme = newTheme;
        if (!theme.Desktop.Enabled)
        {
            Close();
            return;
        }
        if (window is null) Open();
        area = SystemParameters.WorkArea;
        window!.Apply(theme, area);
        viewModel!.Apply(theme, area.Size);
        KeepInPlace();
    }

    public void PaintGlass() => window?.PaintGlass();

    public void KeepInPlace(bool isFullscreen = false)
    {
        if (window is null) return;
        // A game or video in full screen hides the widgets, so they stop measuring.
        window.SetPaused(isFullscreen);
        nativeDesktop.HideIcons();
        nativeDesktop.KeepBehindApps(window.Handle);
        if (area != SystemParameters.WorkArea) Apply(theme);
    }

    public void Dispose() => Close();

    private void Open()
    {
        var actions = new DesktopActions(
            change => ThemeEdited?.Invoke(current => current with { Desktop = change(current.Desktop) }),
            page => SettingsRequested?.Invoke(page),
            system.OpenSettings,
            () => WallpapersRequested?.Invoke());
        viewModel = new DesktopViewModel(readDesktop, services.Files, layouts, services.Tags, icons, files.Actions);
        window = new DesktopWindow(viewModel, services, theme, files.Actions, actions, widgets, nativeDesktop);
        window.Apply(theme, SystemParameters.WorkArea);
        window.Show();
        viewModel.Refresh();
        watcher.Watch(readDesktop.Folders);
    }

    private void Close()
    {
        watcher.Dispose();
        refreshTimer.Stop();
        window?.CloseForGood();
        window = null;
        viewModel = null;
        nativeDesktop.ShowIcons();
    }

    private void RestartRefresh()
    {
        refreshTimer.Stop();
        refreshTimer.Start();
    }
}
