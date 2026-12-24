using System.Windows.Threading;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Shell;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Overview;
using AuraDock.UseCases.Windowing.Previews;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Desktop.Features.Windowing.Overview;

internal sealed class OverviewController(GetOverviewWindows getWindows, IWindowCatalog windows, IWindowCommands commands, PopupCoordinator popups, GlassRenderer glass, IconLoader icons, IWindowThumbnails thumbnails)
{
    // An app takes a moment to close, or asks something first.
    private static readonly TimeSpan CloseDelay = TimeSpan.FromMilliseconds(250);

    private readonly PressDismissal dismissal = new();
    private OverviewWindow? current;

    public void Toggle(ShellTheme theme, double scale)
    {
        if (current is not null)
        {
            current.Leave();
            return;
        }
        if (dismissal.Consume()) return;
        popups.Close();
        var overview = new OverviewWindow(theme, scale, glass, icons, thumbnails, search => popups.CreateResults(search, Close));
        current = overview;
        overview.Deactivated += (_, _) => dismissal.Record();
        overview.Closed += (_, _) =>
        {
            if (current == overview) current = null;
        };
        overview.WindowChosen += windows.Activate;
        overview.CloseRequested += window => CloseWindow(overview, window);
        overview.Show(getWindows.Execute(), true);
    }

    public void Close() => current?.CloseOnce();

    public void Focus() => current?.Activate();

    private void CloseWindow(OverviewWindow overview, AppWindow window)
    {
        commands.Close(window);
        var timer = new DispatcherTimer { Interval = CloseDelay };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            if (current == overview) overview.Show(getWindows.Execute(), false);
        };
        timer.Start();
    }
}
