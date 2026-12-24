using AuraDock.Domain.Windowing.Headers;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Windowing.Catalog;
using AuraDock.Infrastructure.Windowing.Surfaces;
using AuraDock.UseCases.Windowing.Headers;

namespace AuraDock.Infrastructure.Windowing.Headers;

public sealed class WindowHeaders(Action<string> log) : IWindowHeaders
{
    private const uint TitleBarPressedMessage = 0x00A1;
    private const uint EnabledPopupRelation = 6;

    private readonly Dictionary<uint, HeaderOwner> owners = [];
    private readonly CaptionButtonLocator buttons = new();
    private readonly HashSet<string> reported = [];

    public IReadOnlyList<WindowHeader> GetAll()
    {
        var headers = new List<WindowHeader>();
        User32.EnumWindows((window, _) =>
        {
            if (Find(window) is { } header) headers.Add(header);
            else if (WindowInspector.IsAppWindow(window)) ReportUncovered(window);
            return true;
        }, 0);

        // Windows reuses process ids, so closed apps must be forgotten.
        var running = headers.Select(header => header.ProcessId).ToHashSet();
        foreach (var closed in owners.Keys.Where(id => !running.Contains(id)).ToList()) owners.Remove(closed);
        buttons.Forget(window => !User32.IsWindowVisible(window));
        foreach (var header in headers) Report($"{header.ProcessName}: {Describe(header.Coverage)}");
        return headers;
    }

    public WindowHeader? Find(nint handle) => HeaderInspector.TryDescribe(handle, GetOwner, buttons);

    public HeaderColorSample? SampleColor(WindowHeader header) => HeaderColorSampler.TrySample(header);

    public void Paint(nint handle, string color) => HeaderPaint.Apply(handle, color);

    public void RestorePaint(nint handle) => HeaderPaint.Restore(handle);

    public void PlaceOver(nint overlay, WindowHeader header) => OverlayWindow.PlaceOver(overlay, header.Handle, header.Bounds, header.IsActive);

    public void KeepInFront(nint overlay, nint window) => OverlayWindow.KeepInFront(overlay, window);

    // A window waiting for a dialog sends the focus to that dialog, as Windows does.
    public void Activate(WindowHeader header)
    {
        var popup = header.IsEnabled ? 0 : User32.GetWindow(header.Handle, EnabledPopupRelation);
        ForegroundWindow.Activate(popup == 0 ? header.Handle : popup);
    }

    // The app receives the press as if it came from its own title bar, so moving, snapping and resizing stay native.
    public void Press(WindowHeader header, HeaderZone zone)
    {
        Activate(header);
        if (!header.IsEnabled || !User32.GetCursorPos(out var cursor)) return;
        User32.ReleaseCapture();
        var position = (nint)((cursor.Y << 16) | (cursor.X & 0xFFFF));
        User32.PostMessageW(header.Handle, TitleBarPressedMessage, ToHitTest(zone), position);
    }

    private static string Describe(HeaderCoverage coverage) => coverage switch
    {
        HeaderCoverage.Full => "header inteiro",
        HeaderCoverage.Buttons => "só os botões",
        _ => "só os botões, por cima dos símbolos originais"
    };

    private void ReportUncovered(nint window)
    {
        if (WindowInspector.IsOnScreen(window)) Report($"{WindowInspector.Describe(window).ProcessName}: sem botões reconhecidos");
    }

    private void Report(string message)
    {
        if (reported.Add(message)) log($"Header, {message}");
    }

    private static nint ToHitTest(HeaderZone zone) => zone switch
    {
        HeaderZone.Top => 12,
        HeaderZone.TopLeft => 13,
        HeaderZone.TopRight => 14,
        _ => 2
    };

    private HeaderOwner GetOwner(uint processId)
    {
        if (owners.TryGetValue(processId, out var known)) return known;
        var name = Path.GetFileNameWithoutExtension(ProcessPath.Get(processId));
        return owners[processId] = new HeaderOwner(name, name.Length > 0 && CanControl(processId));
    }

    // Windows drops our input to apps running as administrator, and a header that ignores clicks is worse than none.
    private static bool CanControl(uint processId)
    {
        var process = Kernel32.OpenProcess(Kernel32.QueryInformation, false, processId);
        if (process == 0) return false;
        Kernel32.CloseHandle(process);
        return true;
    }
}
