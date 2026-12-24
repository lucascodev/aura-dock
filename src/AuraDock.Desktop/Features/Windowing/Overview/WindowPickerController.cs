using System.Windows;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Features.Windowing.Previews;
using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Previews;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Desktop.Features.Windowing.Overview;

internal sealed class WindowPickerController(IWindowCommands commands, IconLoader icons, WindowPreviews previews, IWindowThumbnails thumbnails)
{
    // An app takes a moment to close, or asks something first.
    private static readonly TimeSpan CloseDelay = TimeSpan.FromMilliseconds(250);

    private readonly PressDismissal dismissal = new();
    private WindowPicker? current;
    private DockEntry? shown;

    public event Action<AppWindow>? WindowChosen;

    // Clicking the same icon again only closes it.
    public void Toggle(DockEntry entry, Func<IReadOnlyList<AppWindow>> getWindows, FrameworkElement anchor, ShellTheme theme, double scale)
    {
        var isSame = shown == entry && (current is not null || dismissal.Consume());
        Close();
        if (isSame) return;

        var picker = new WindowPicker(theme, scale, icons, previews, thumbnails);
        var place = PopupPlacement.BesideDock(anchor, theme.Dock.Position);
        current = picker;
        shown = entry;
        picker.Deactivated += (_, _) => dismissal.Record();
        picker.Closed += (_, _) =>
        {
            if (current == picker) current = null;
        };
        picker.WindowChosen += window => WindowChosen?.Invoke(window);
        picker.CloseRequested += window => CloseWindow(picker, window, getWindows, place);
        picker.Show(getWindows(), place);
    }

    public void Close() => current?.CloseOnce();

    private void CloseWindow(WindowPicker picker, AppWindow window, Func<IReadOnlyList<AppWindow>> getWindows, Func<Size, Point> place)
    {
        commands.Close(window);
        var timer = new DispatcherTimer { Interval = CloseDelay };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            if (current != picker) return;
            var remaining = getWindows();
            if (remaining.Count > 0) picker.Show(remaining, place);
            else picker.CloseOnce();
        };
        timer.Start();
    }
}
