using System.Windows;
using System.Windows.Interop;
using AuraDock.Desktop.Features.Windowing.Previews;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Windowing;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing.Motion;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Motion;
using AuraDock.UseCases.Windowing.Previews;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Desktop.Features.Windowing.Motion;

internal sealed class WindowMotionController(IWindowCatalog windows, IWindowCommands commands, WindowPreviews previews, IWindowThumbnails thumbnails, IScreenPictures screen, INativeMinimizeAnimation nativeAnimation) : IWindowCommands, IDisposable
{
    private const int MaximumPictures = 5;
    private const int CornerRadius = 8;

    private readonly WindowMotionPlayer player = new(thumbnails, screen);
    // Windows moves a minimizing window off screen before telling anyone, so the last known place is kept here.
    private readonly Dictionary<nint, AppWindow> lastPlaces = [];
    // A minimized window cannot be drawn again, so what it looked like is kept for the way back.
    private readonly Dictionary<nint, (WindowPicture Picture, ScreenRect Area)> pictures = [];
    private Func<nint, PictureLayer?> getHeader = _ => null;
    private Func<AppWindow, Rect?> getIconBounds = _ => null;
    private Action<AppWindow> reservePlace = _ => { };
    private ShellTheme theme = new();

    public double Scale
    {
        get;
        set
        {
            field = value;
            player.Fit(value);
        }
    } = 1;

    private bool AnimatesMinimize => theme.Animation.Minimize != MinimizeAnimation.None;

    public void Attach(Func<AppWindow, Rect?> findIconBounds, Action<AppWindow> reserveIcon, Func<nint, PictureLayer?> drawHeader)
    {
        reservePlace = reserveIcon;
        getIconBounds = findIconBounds;
        getHeader = drawHeader;
    }

    public void Apply(ShellTheme newTheme)
    {
        theme = newTheme;
        nativeAnimation.SetSuspended(AnimatesMinimize);
        if (AnimatesMinimize || theme.Animation.AnimateZoom) player.Prepare();
    }

    public void Remember(IReadOnlyList<AppWindow> open)
    {
        foreach (var window in open)
        {
            if (!window.IsMinimized) lastPlaces[window.Handle] = window;
        }
        var handles = open.Select(window => window.Handle).ToHashSet();
        foreach (var closed in lastPlaces.Keys.Where(handle => !handles.Contains(handle)).ToList())
        {
            lastPlaces.Remove(closed);
            pictures.Remove(closed);
            previews.Remove(closed);
        }
    }

    public void OnMinimizing(nint handle)
    {
        if (lastPlaces.TryGetValue(handle, out var known)) reservePlace(known);
        if (!AnimatesMinimize || FindPath(handle) is not { } path) return;
        var motion = CaptureMinimizing(path) is { } picture ? CreateMotion(path, picture, progress => progress) : null;
        player.TryPlay(new WindowMotion(handle, theme.Animation.MinimizeDurationMs, progress => GetPlace(path, progress))
        {
            Picture = motion,
            GetOpacity = MinimizeMotion.GetOpacity
        });
    }

    public void Bring(AppWindow window)
    {
        if (window.IsMinimized) Restore(window, () => commands.Bring(window));
        else commands.Bring(window);
    }

    // For our own windows, which come back in the same way as the ones of the apps.
    public void Bring(Window window)
    {
        if (window.WindowState == WindowState.Minimized) Bring(windows.Describe(new WindowInteropHelper(window).Handle));
        else window.Activate();
    }

    // The copy flies out of the dock first, and the real window appears when it lands.
    private void Restore(AppWindow window, Action activate)
    {
        if (!AnimatesMinimize || FindPath(window.Handle) is not { } path)
        {
            activate();
            return;
        }
        var motion = pictures.TryGetValue(window.Handle, out var kept) && kept.Area == path.Visible
            ? CreateMotion(path, kept.Picture, progress => 1 - progress)
            : null;
        var isPlaying = player.TryPlay(new WindowMotion(window.Handle, theme.Animation.MinimizeDurationMs, progress => GetPlace(path, 1 - progress))
        {
            Picture = motion,
            GetOpacity = progress => MinimizeMotion.GetOpacity(1 - progress),
            Arrived = activate
        });
        if (!isPlaying) activate();
    }

    public void ToggleMaximize(AppWindow window)
    {
        var isPlaying = theme.Animation.AnimateZoom
            && IsOnPrimaryScreen(window.Bounds)
            && player.TryPlay(window.IsMaximized ? CreateShrink(window) : CreateGrow(window));
        if (!isPlaying) commands.ToggleMaximize(window);
    }

    // The picture covers the window first, and the real one leaves behind it.
    public void Minimize(AppWindow window)
    {
        if (!window.IsMinimized) lastPlaces[window.Handle] = window;
        var picture = CaptureActive(window);
        reservePlace(window);
        if (!AnimatesMinimize || FindPath(window.Handle) is not { } path || picture is null)
        {
            if (picture is not null) previews.Set(window.Handle, picture);
            commands.Minimize(window);
            return;
        }
        Keep(window.Handle, picture, path.Visible);
        var isPlaying = player.TryPlay(new WindowMotion(window.Handle, theme.Animation.MinimizeDurationMs, progress => GetPlace(path, progress))
        {
            Picture = CreateMotion(path, picture, progress => progress),
            GetOpacity = MinimizeMotion.GetOpacity,
            Started = () => commands.Minimize(window)
        });
        if (!isPlaying) commands.Minimize(window);
    }

    public void SnapLeft(AppWindow window) => commands.SnapLeft(window);

    public void SnapRight(AppWindow window) => commands.SnapRight(window);

    public void Close(AppWindow window) => commands.Close(window);

    public void Dispose()
    {
        player.Dispose();
        nativeAnimation.Dispose();
    }

    private WindowMotion CreateGrow(AppWindow window)
    {
        var area = SystemParameters.WorkArea;
        var target = new ScreenRect(area.Left * Scale, area.Top * Scale, area.Width * Scale, area.Height * Scale);
        return new WindowMotion(window.Handle, theme.Animation.ZoomDurationMs, progress => MinimizeMotion.GetScaledWindow(window.Bounds, target, progress))
        {
            Picture = CreateZoom(window, () => target),
            Arrived = () => commands.ToggleMaximize(window)
        };
    }

    private PictureMotion? CreateZoom(AppWindow window, Func<ScreenRect> getTarget) => CaptureActive(window) is { } picture
        ? new PictureMotion(picture, progress => MinimizeMotion.GetScaledRows(GetPartOnScreen(window.Bounds), getTarget(), progress))
        : null;

    // The copy covers the screen while the real window shrinks behind it, and then follows to the same place.
    private WindowMotion CreateShrink(AppWindow window)
    {
        var target = window.Bounds;
        return new WindowMotion(window.Handle, theme.Animation.ZoomDurationMs, progress => MinimizeMotion.GetScaledWindow(window.Bounds, target, progress))
        {
            Picture = CreateZoom(window, () => target),
            Started = () => commands.ToggleMaximize(window),
            IsReady = () =>
            {
                var current = windows.Describe(window.Handle);
                if (current.IsMaximized || current.Bounds == window.Bounds) return false;
                target = current.Bounds;
                return true;
            }
        };
    }

    // The icons change size and place during the flight, because the stage takes the pointer away from the dock.
    private sealed record Path(AppWindow Window, ScreenRect Visible, Func<ScreenRect> GetTarget, bool IsGenie);

    private Path? FindPath(nint handle)
    {
        if (!lastPlaces.TryGetValue(handle, out var window) || !IsOnPrimaryScreen(window.Bounds)) return null;

        var visible = GetPartOnScreen(window.Bounds);
        if (FindTarget(window, visible) is not { } target) return null;
        // The funnel only makes sense when the window sits above its icon.
        var isGenie = theme.Animation.Minimize == MinimizeAnimation.Genie && theme.Dock.Position == DockPosition.Bottom && visible.Top < target.Top;
        return new Path(window, visible, () => target = FindTarget(window, visible) ?? target, isGenie);
    }

    private ScreenRect? FindTarget(AppWindow window, ScreenRect visible) => getIconBounds(window) is { Width: > 0, Height: > 0 } icon
        ? MinimizeMotion.FitInside(new ScreenRect(icon.Left * Scale, icon.Top * Scale, icon.Width * Scale, icon.Height * Scale), visible)
        : null;

    private static ScreenRect GetPlace(Path path, double progress) => MinimizeMotion.GetScaledWindow(path.Window.Bounds, path.GetTarget(), MinimizeMotion.GetTravel(progress));

    private static PictureMotion CreateMotion(Path path, WindowPicture picture, Func<double, double> getProgress) => new(picture, progress =>
    {
        var travel = MinimizeMotion.GetTravel(getProgress(progress));
        return path.IsGenie
            ? MinimizeMotion.GetGenieRows(path.Visible, path.GetTarget(), travel)
            : MinimizeMotion.GetScaledRows(path.Visible, path.GetTarget(), travel);
    });

    // The window in use has nothing over it, so the screen already shows it together with our buttons.
    private WindowPicture? CaptureActive(AppWindow window)
    {
        if (window.IsMinimized || windows.GetActiveWindow()?.Handle != window.Handle) return null;
        var picture = screen.TryRead(GetPartOnScreen(window.Bounds));
        if (!window.IsMaximized) picture?.RoundCorners((int)Math.Round(CornerRadius * Scale));
        return picture;
    }

    // Used when something else minimizes the window, which is already gone when we find out.
    private WindowPicture? CaptureMinimizing(Path path)
    {
        var handle = path.Window.Handle;
        var header = getHeader(handle);
        if (player.TryCapture(handle, path.Window.Bounds, path.Visible) is not { } picture) return null;
        // The header is a window of its own and does not come with the image of the app.
        if (header is not null) picture.Draw(header.MoveBy(-(int)path.Visible.Left, -(int)path.Visible.Top));
        if (!path.Window.IsMaximized) picture.RoundCorners((int)Math.Round(CornerRadius * Scale));
        Keep(handle, picture, path.Visible);
        return picture;
    }

    private void Keep(nint handle, WindowPicture picture, ScreenRect area)
    {
        pictures.Remove(handle);
        if (pictures.Count >= MaximumPictures) pictures.Remove(pictures.Keys.First());
        pictures[handle] = (picture, area);
        previews.Set(handle, picture);
    }

    private ScreenRect GetPartOnScreen(ScreenRect bounds)
    {
        var left = Math.Max(0, bounds.Left);
        var top = Math.Max(0, bounds.Top);
        var right = Math.Min(Math.Round(SystemParameters.PrimaryScreenWidth * Scale), bounds.Right);
        var bottom = Math.Min(Math.Round(SystemParameters.PrimaryScreenHeight * Scale), bounds.Bottom);
        return new ScreenRect(left, top, right - left, bottom - top);
    }

    private bool IsOnPrimaryScreen(ScreenRect bounds) =>
        bounds.Width > 0 && bounds.Height > 0
        && bounds.CenterX >= 0 && bounds.CenterX <= SystemParameters.PrimaryScreenWidth * Scale
        && bounds.CenterY >= 0 && bounds.CenterY <= SystemParameters.PrimaryScreenHeight * Scale;
}
