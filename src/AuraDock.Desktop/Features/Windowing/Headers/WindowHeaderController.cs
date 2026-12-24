using System.Windows;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.TopBar;
using AuraDock.Domain.Theming.Windowing;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing.Headers;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Headers;
using AuraDock.UseCases.Windowing.Previews;
using AuraDock.UseCases.Windowing.Snapping;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Desktop.Features.Windowing.Headers;

// Nothing in the apps is changed for good: closing Aura Dock removes the overlays and gives the original header back.
internal sealed class WindowHeaderController : IDisposable
{
    private readonly IWindowHeaders headers;
    private readonly IWindowHeaderMonitor monitor;
    private readonly IWindowCatalog windows;
    private const long SampleIntervalMs = 400;
    // Longer than the animations of Windows for opening, activating and resizing.
    private const long SettleMs = 1200;
    private const long ChangeMs = 350;
    private const long DrawingLifeMs = 1000;

    private readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
    private readonly HashSet<nint> changed = [];
    private readonly Dictionary<nint, HeaderWindow> overlays = [];
    private readonly Dictionary<nint, long> sampled = [];
    private readonly HeaderColorMemory memory = new();
    private readonly Dictionary<nint, (HeaderLook Look, long TrustedUntil)> looks = [];
    private readonly Dictionary<nint, long> settling = [];
    private readonly DispatcherTimer settleTimer = new() { Interval = TimeSpan.FromMilliseconds(60) };
    private (nint Handle, PictureLayer? Picture, long Time) lastDrawing;
    private readonly DispatcherTimer moveTimer = new() { Interval = TimeSpan.FromMilliseconds(40) };
    private readonly SnapBarTracker snapBar = new();
    private nint moving;
    private readonly Dictionary<nint, (string ProcessName, string Color)> painted = [];
    private ShellTheme theme = new() { Header = new HeaderTheme { Enabled = false } };
    private HeaderColors colors = HeaderColors.From(new ShellTheme());

    public WindowHeaderController(IWindowHeaders headers, IWindowHeaderMonitor monitor, IWindowCatalog windows)
    {
        this.headers = headers;
        this.monitor = monitor;
        this.windows = windows;
        moveTimer.Tick += (_, _) => FollowMove();
        settleTimer.Tick += (_, _) => BlendSettling();
        monitor.Changed += QueueChange;
        monitor.ActiveWindowChanged += OnActiveWindowChanged;
    }

    public event Action<AppWindow, WindowCommand>? CommandRequested;
    public event Action<AppWindow, Point>? MenuRequested;

    public void Apply(ShellTheme newTheme)
    {
        theme = newTheme;
        colors = HeaderColors.From(theme);
        foreach (var overlay in overlays.Values) overlay.Apply(theme, colors);
        RestoreUncovered();
        Refresh();
    }

    public void Refresh()
    {
        if (!theme.Header.Enabled && overlays.Count == 0) return;
        var covered = theme.Header.Enabled
            ? headers.GetAll().Where(theme.Header.Covers).ToList()
            : [];

        var handles = covered.Select(header => header.Handle).ToHashSet();
        foreach (var gone in overlays.Keys.Where(handle => !handles.Contains(handle)).ToList()) Remove(gone);
        memory.Forget(handle => !overlays.ContainsKey(handle) && !windows.Exists(handle));
        monitor.Watch(covered.Select(header => header.ProcessId).ToHashSet());
        foreach (var header in covered) Show(header);
    }

    // The overlay leaves as soon as the app starts to minimize, sometimes before the animation asks for its picture.
    public PictureLayer? Draw(nint handle)
    {
        if (overlays.TryGetValue(handle, out var overlay) && overlay.IsVisible) return overlay.Draw();
        return lastDrawing.Handle == handle && Environment.TickCount64 - lastDrawing.Time < DrawingLifeMs ? lastDrawing.Picture : null;
    }

    // Near the top edge Windows shrinks the dragged window to a miniature without telling its new size,
    // and an overlay of the original size would float alone on the screen.
    public void BeginMove(nint handle, bool hasNativeSnapBar)
    {
        moving = handle;
        snapBar.Begin(WindowPlatform.Pointer.Position.Y);
        if (hasNativeSnapBar) moveTimer.Start();
    }

    public void EndMove()
    {
        moveTimer.Stop();
        snapBar.Begin(int.MaxValue);
        moving = 0;
        Refresh();
    }

    public void Dispose()
    {
        moveTimer.Stop();
        settleTimer.Stop();
        monitor.Dispose();
        foreach (var handle in overlays.Keys.ToList()) Remove(handle);
        RestorePaint();
    }

    public void RestorePaint()
    {
        foreach (var handle in painted.Keys) headers.RestorePaint(handle);
        painted.Clear();
    }

    // The click that activates an app also raises it over its overlay, so this one cannot wait for the full refresh.
    private void OnActiveWindowChanged(nint handle)
    {
        if (overlays.TryGetValue(handle, out var overlay)) headers.KeepInFront(overlay.Handle, handle);
        dispatcher.BeginInvoke(DispatcherPriority.Send, () =>
        {
            Refresh();
            Settle(handle);
        });
    }

    // Windows also tells about changes in the middle of our own calls, such as closing an overlay. Each one waits for its turn.
    private void QueueChange(nint handle)
    {
        if (!overlays.ContainsKey(handle) || !changed.Add(handle)) return;
        dispatcher.BeginInvoke(DispatcherPriority.Send, () =>
        {
            changed.Remove(handle);
            OnWindowChanged(handle);
        });
    }

    private void FollowMove()
    {
        snapBar.Move(WindowPlatform.Pointer.Position.Y);
        OnWindowChanged(moving);
    }

    private void OnWindowChanged(nint handle)
    {
        if (!overlays.ContainsKey(handle)) return;
        if (headers.Find(handle) is { } header) Show(header);
        else Remove(handle);
    }

    private void Show(WindowHeader header)
    {
        if (header.Coverage == HeaderCoverage.Full) Paint(header);
        if (!overlays.TryGetValue(header.Handle, out var overlay))
        {
            overlay = Create(header.Handle);
            overlays[header.Handle] = overlay;
            Settle(header.Handle);
        }
        overlay.Update(header);
        if (header.Handle == moving && snapBar.IsOpen)
        {
            overlay.Hide();
            return;
        }
        if (header.Coverage == HeaderCoverage.Buttons) BlendWithApp(overlay, header);
        headers.PlaceOver(overlay.Handle, header);
        if (overlay.IsVisible) return;
        overlay.Show();
        // Showing a window raises it, which would leave it above windows that cover this app.
        headers.PlaceOver(overlay.Handle, header);
    }

    private void Paint(WindowHeader header)
    {
        if (painted.TryGetValue(header.Handle, out var paint) && paint.Color == colors.Background) return;
        headers.Paint(header.Handle, colors.Background);
        painted[header.Handle] = (header.ProcessName, colors.Background);
    }

    // The app chooses its own header color and changes it with focus or theme, so it is read from the screen.
    private void BlendWithApp(HeaderWindow overlay, WindowHeader header)
    {
        // The bar of snap layouts may be over the spot where the color is read.
        if (moving != 0) return;
        var now = Environment.TickCount64;
        var look = HeaderLook.Of(header);
        if (!looks.TryGetValue(header.Handle, out var current) || current.Look != look)
        {
            var known = memory.Find(header);
            // During the change the screen shows a mix of two colors, so a known one is trusted until it ends.
            looks[header.Handle] = (look, known is null ? now : now + ChangeMs);
            sampled.Remove(header.Handle);
            Settle(header.Handle);
            if (known is not null) overlay.Blend(known, false);
        }
        if (now < looks[header.Handle].TrustedUntil) return;
        if (sampled.TryGetValue(header.Handle, out var last) && now - last < SampleIntervalMs) return;
        sampled[header.Handle] = now;
        if (headers.SampleColor(header) is { } sample)
        {
            memory.Remember(header, sample);
            overlay.Blend(sample, overlay.HasBackground);
        }
        else if (!overlay.HasBackground)
        {
            overlay.SetBackground(colors.Background);
        }
    }

    // While a window fades in, its color on screen is mixed with what is behind it, so it is read again until it stops changing.
    private void Settle(nint handle)
    {
        if (!overlays.ContainsKey(handle)) return;
        settling[handle] = Environment.TickCount64 + SettleMs;
        settleTimer.Start();
    }

    private void BlendSettling()
    {
        foreach (var (handle, end) in settling.ToList())
        {
            if (Environment.TickCount64 > end || !overlays.TryGetValue(handle, out var overlay))
            {
                settling.Remove(handle);
                continue;
            }
            if (headers.Find(handle) is not { Coverage: HeaderCoverage.Buttons } header) continue;
            sampled.Remove(handle);
            BlendWithApp(overlay, header);
        }
        if (settling.Count == 0) settleTimer.Stop();
    }

    private HeaderWindow Create(nint target)
    {
        var overlay = new HeaderWindow();
        overlay.Apply(theme, colors);
        overlay.Pressed += zone => Press(target, zone);
        overlay.CommandRequested += command => RunCommand(target, command);
        overlay.MenuRequested += point => MenuRequested?.Invoke(windows.Describe(target), point);
        return overlay;
    }

    private void Press(nint target, HeaderZone zone)
    {
        if (headers.Find(target) is { } header) headers.Press(header, zone);
    }

    private void RunCommand(nint target, WindowCommand command)
    {
        if (headers.Find(target) is not { } header) return;
        if (header.IsEnabled) CommandRequested?.Invoke(windows.Describe(target), command);
        else headers.Activate(header);
    }

    private void Remove(nint handle)
    {
        if (!overlays.Remove(handle, out var overlay)) return;
        if (overlay.IsVisible) lastDrawing = (handle, overlay.Draw(), Environment.TickCount64);
        overlay.Close();
        sampled.Remove(handle);
        looks.Remove(handle);
    }

    private void RestoreUncovered()
    {
        foreach (var (handle, paint) in painted.Where(entry => !theme.Header.Covers(entry.Value.ProcessName)).ToList())
        {
            headers.RestorePaint(handle);
            painted.Remove(handle);
        }
    }
}
