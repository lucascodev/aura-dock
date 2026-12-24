using System.Windows.Interop;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Theming.Windowing;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Terminal.Plugins;
using AuraDock.UseCases.Windowing.Placement;
using AuraDock.UseCases.Windowing.Snapping;

namespace AuraDock.Desktop.Features.Windowing.Snapping;

internal sealed class SnapController : IDisposable
{
    private const int TopMargin = 8;

    private readonly IWindowPlacement placement;
    private readonly INativeSnapBar nativeBar;
    private readonly JointResize jointResize;
    private readonly DispatcherTimer settleTimer = new() { Interval = TimeSpan.FromMilliseconds(150) };
    private bool hasResized;
    private readonly SnapBarTracker tracker = new();
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(20) };
    private ShellTheme theme = new() { Snap = new SnapTheme { Enabled = false } };
    private SnapBarWindow? bar;
    private SnapPreviewWindow? preview;
    private nint moving;
    private ScreenRect initial;
    private bool wasMaximized;
    private ScreenRect area;
    private ScreenRect? selected;

    public SnapController(IWindowPlacement placement, INativeSnapBar nativeBar, JointResize jointResize)
    {
        this.placement = placement;
        this.nativeBar = nativeBar;
        this.jointResize = jointResize;
        settleTimer.Tick += (_, _) =>
        {
            settleTimer.Stop();
            jointResize.Settle();
        };
        timer.Tick += (_, _) => Follow();
    }

    public double Scale { get; set; } = 1;
    public bool IsEnabled => theme.Snap.Enabled;

    public void Apply(ShellTheme newTheme)
    {
        theme = newTheme;
        if (theme.Snap.Enabled) nativeBar.Disable();
        else nativeBar.Restore();
    }

    public void Begin(nint window)
    {
        Close();
        settleTimer.Stop();
        hasResized = false;
        if (!IsEnabled || !placement.CanResize(window)) return;
        moving = window;
        initial = placement.GetBounds(window);
        wasMaximized = placement.IsMaximized(window);
        var (x, y) = WindowPlatform.Pointer.Position;
        area = placement.GetFreeArea(x, y);
        tracker.Begin(GetDistance(y));
        if (theme.Snap.ResizesTogether) jointResize.Begin(window, theme.Snap.Gap);
        timer.Start();
    }

    public void End()
    {
        var window = moving;
        var zone = selected;
        if (hasResized && theme.Snap.ResizesTogether)
        {
            jointResize.Follow();
            settleTimer.Start();
        }
        Close();
        // Esc ends the drag with the button still pressed, and means giving up.
        if (window == 0 || zone is not { } chosen || WindowPlatform.Pointer.IsPressed) return;
        // Windows finishes its own handling of the drop first.
        timer.Dispatcher.BeginInvoke(DispatcherPriority.Background, () => Snap(window, chosen));
    }

    public void Dispose()
    {
        settleTimer.Stop();
        Close();
        nativeBar.Restore();
    }

    private void Snap(nint window, ScreenRect zone)
    {
        if (SnapZone.IsWholeArea(zone) && theme.Snap.Gap == 0) placement.Maximize(window);
        else placement.Place(window, SnapZone.Place(zone, area, theme.Snap.Gap));
    }

    private void Follow()
    {
        var (x, y) = WindowPlatform.Pointer.Position;
        if (bar is null) area = placement.GetFreeArea(x, y);
        tracker.Move(GetDistance(y));
        if (IsResizing())
        {
            HideBar();
            hasResized = true;
            if (theme.Snap.ResizesTogether) jointResize.Follow();
            return;
        }
        if (!tracker.IsOpen)
        {
            if (bar is not null) HideBar();
            Select(HasMoved() ? SnapEdges.Find(x, y, area) : null);
            return;
        }
        if (bar is null)
        {
            bar = new SnapBarWindow(SnapLayoutCatalog.Get(area), theme);
            bar.ShowAt(x, area, Scale);
        }
        Select(bar.Highlight(x, y) ?? SnapEdges.Find(x, y, area));
    }

    // Measured from the free area, because the top bar takes the edge of the screen.
    private int GetDistance(int y) => (int)(y - area.Top) + TopMargin;

    // The same event announces a resize, which changes the size while a drag does not.
    private bool IsResizing()
    {
        if (wasMaximized) return false;
        var bounds = placement.GetBounds(moving);
        return bounds.Width != initial.Width || bounds.Height != initial.Height;
    }

    // Pressing a header that already touches the edge must not snap it.
    private bool HasMoved()
    {
        var bounds = placement.GetBounds(moving);
        return bounds.Left != initial.Left || bounds.Top != initial.Top;
    }

    private void Select(ScreenRect? zone)
    {
        if (zone == selected) return;
        selected = zone;
        if (zone is not { } chosen || !theme.Snap.ShowPreview)
        {
            preview?.Hide();
            return;
        }
        preview ??= new SnapPreviewWindow(theme);
        preview.ShowAt(SnapZone.Place(chosen, area, theme.Snap.Gap), bar is null ? 0 : new WindowInteropHelper(bar).Handle);
    }

    private void HideBar()
    {
        selected = null;
        bar?.Close();
        bar = null;
        preview?.Close();
        preview = null;
    }

    private void Close()
    {
        timer.Stop();
        moving = 0;
        HideBar();
    }
}
