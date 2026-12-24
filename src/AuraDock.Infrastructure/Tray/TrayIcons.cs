using System.Runtime.InteropServices;
using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.ShellObjects;
using AuraDock.Infrastructure.Native.Windowing;
using AuraDock.Infrastructure.Tray.Messages;
using AuraDock.Infrastructure.Windowing.Catalog;
using AuraDock.Infrastructure.Windowing.Surfaces;
using AuraDock.UseCases.Tray;

namespace AuraDock.Infrastructure.Tray;

// Apps send their tray icons to the first window named like the taskbar. This one stands in front of it,
// takes note of each icon and passes every message on, so the tray of Windows keeps working as before.
public sealed class TrayIcons(Action<string> log) : ITrayIcons
{
    private const uint CopyDataMessage = 0x004A;
    private const uint CloseMessage = 0x0010;
    private const uint DestroyMessage = 0x0002;
    private const uint CommandMessage = 0x0111;
    private const uint TimerMessage = 0x0113;
    private const uint FirstUserMessage = 0x0400;
    private const uint StopMessage = 0x8001;
    private const uint AbortIfHung = 0x0002;
    private const uint ForwardTimeoutMs = 2000;
    private const uint CheckIntervalMs = 1000;
    private const nint TrayData = 1;
    private const nint PlaceData = 3;
    private const uint PopupStyle = 0x80000000;
    private const uint ToolWindowStyle = 0x80;
    private const uint TopmostStyle = 0x8;

    private readonly TrayRegistry registry = new(IconHandleReader.Read, GetProcessName);
    private User32.WindowProcedure? procedure;
    private volatile nint window;

    public event Action? Changed;

    public IReadOnlyList<TrayIcon> GetAll() => registry.GetVisible();

    // A thread of its own keeps apps from waiting for the interface, and the interface from waiting for Explorer.
    public void Start()
    {
        var thread = new Thread(Run) { IsBackground = true, Name = "Tray" };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
    }

    public void Click(string key, TrayClick click, ScreenRect place)
    {
        if (registry.FindTarget(key) is not { } target) return;
        registry.SetPlace(key, place);
        ForegroundWindow.AllowOthers();
        User32.GetCursorPos(out var cursor);
        foreach (var (first, second) in TrayClickMessages.Create(click, target.Id, target.Version, cursor.X, cursor.Y))
        {
            User32.PostMessageW((nint)target.Window, target.Callback, first, second);
        }
    }

    public void Dispose()
    {
        if (window != 0) User32.PostMessageW(window, StopMessage, 0, 0);
    }

    private void Run()
    {
        procedure = OnMessage;
        var module = Kernel32.GetModuleHandleW(null);
        var definition = new WindowClass { Length = Marshal.SizeOf<WindowClass>(), Procedure = Marshal.GetFunctionPointerForDelegate(procedure), Instance = module, ClassName = NativeTrayWindow.ClassName };
        if (User32.RegisterClassExW(ref definition) == 0)
        {
            log($"Tray, failed to register the window: {Marshal.GetLastPInvokeError()}");
            return;
        }
        window = User32.CreateWindowExW(TopmostStyle | ToolWindowStyle, NativeTrayWindow.ClassName, "", PopupStyle, 0, 0, 0, 0, 0, 0, module, 0);
        if (window == 0)
        {
            log($"Tray, failed to create the window: {Marshal.GetLastPInvokeError()}");
            return;
        }

        StayInFront();
        User32.SetTimer(window, 1, CheckIntervalMs, 0);
        // Apps answer this announcement by adding their icons again.
        User32.PostMessageW(User32.BroadcastWindow, User32.RegisterWindowMessageW("TaskbarCreated"), 0, 0);
        while (User32.GetMessageW(out var message, 0, 0, 0) > 0) User32.DispatchMessageW(ref message);
    }

    private nint OnMessage(nint handle, uint message, nint first, nint second)
    {
        switch (message)
        {
            case CopyDataMessage:
                return OnData(first, second);
            case TimerMessage:
                StayInFront();
                if (registry.RemoveWhere(owner => !User32.IsWindow((nint)owner))) Changed?.Invoke();
                return 0;
            case CloseMessage:
                return 0;
            case StopMessage:
                User32.DestroyWindow(handle);
                return 0;
            case DestroyMessage:
                window = 0;
                User32.PostQuitMessage(0);
                return 0;
            case CommandMessage or >= FirstUserMessage:
                // Shortcuts such as "minimize all" are sent straight to the taskbar.
                var taskbar = NativeTrayWindow.Find();
                if (taskbar != 0) User32.PostMessageW(taskbar, message, first, second);
                return 0;
            default:
                return User32.DefWindowProcW(handle, message, first, second);
        }
    }

    private nint OnData(nint sender, nint data)
    {
        // Explorer would answer with the place in its own hidden taskbar, and the app would open its panel far from the icon.
        if (ReadPlaceRequest(data) is { } question && registry.FindPlace(question) is { } place) return question.Answer(place);

        var isKnown = Read(data) is { } request && registry.Apply(request);
        if (isKnown) Changed?.Invoke();

        var taskbar = NativeTrayWindow.Find();
        nint answer = 0;
        if (taskbar != 0) User32.SendMessageTimeoutW(taskbar, CopyDataMessage, sender, data, AbortIfHung, ForwardTimeoutMs, out answer);
        // Explorer refuses an icon it already has, and the app must not take that as a failure.
        return isKnown ? 1 : answer;
    }

    private static TrayMessage? Read(nint data) => ReadBytes(data, TrayData, TrayMessage.Length) is { } bytes ? TrayMessage.TryParse(bytes) : null;

    private static TrayPlaceRequest? ReadPlaceRequest(nint data) => ReadBytes(data, PlaceData, TrayPlaceRequest.Length) is { } bytes ? TrayPlaceRequest.TryParse(bytes) : null;

    private static byte[]? ReadBytes(nint data, nint kind, int length)
    {
        var copy = Marshal.PtrToStructure<CopyData>(data);
        if (copy.Kind != kind || copy.Length < length) return null;
        var bytes = new byte[length];
        Marshal.Copy(copy.Data, bytes, 0, bytes.Length);
        return bytes;
    }

    private void StayInFront()
    {
        if (User32.FindWindowW(NativeTrayWindow.ClassName, null) != window) OverlayWindow.RaiseToTop(window);
    }

    private static string GetProcessName(uint owner)
    {
        User32.GetWindowThreadProcessId((nint)owner, out var processId);
        return Path.GetFileNameWithoutExtension(ProcessPath.Get(processId));
    }
}
