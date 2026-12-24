using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Keys;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Shortcuts;

namespace AuraDock.Infrastructure.Shortcuts;

public sealed class ShellShortcuts : IShellShortcuts
{
    private const uint QuitMessage = 0x0012;
    private const uint InjectedFlag = 0x10;
    private const uint ReleasedFlag = 0x80;
    private const int ShiftKey = 0x10;
    private const int ControlKey = 0x11;
    // The one on the right types characters in many layouts, and reaches here as Ctrl+Alt.
    private const int LeftAltKey = 0xA4;
    private const int LeftWindows = 0x5B;
    private const int RightWindows = 0x5C;
    // Not assigned to any key, so no app reacts to it.
    private const ushort UnusedKey = 0xE8;

    private readonly ShortcutTracker tracker = new();
    private readonly Action<string> log;
    private KeyboardHook.Procedure? procedure;
    private volatile uint threadId;

    // Every key passes through here, and a thread of its own keeps typing from waiting for the interface.
    public ShellShortcuts(Action<string> log)
    {
        this.log = log;
        new Thread(Run) { IsBackground = true, Name = "Shortcuts", Priority = ThreadPriority.Highest }.Start();
    }

    public event Action<ShellShortcut>? Pressed;

    public void Apply(IReadOnlyDictionary<KeyCombination, ShellShortcut> keys) => tracker.Keys = keys;

    public void Dispose()
    {
        Apply(new Dictionary<KeyCombination, ShellShortcut>());
        if (threadId != 0) KeyboardHook.PostThreadMessageW(threadId, QuitMessage, 0, 0);
    }

    private void Run()
    {
        procedure = OnKey;
        threadId = KeyboardHook.GetCurrentThreadId();
        var hook = KeyboardHook.SetWindowsHookExW(KeyboardHook.LowLevelKeyboard, procedure, Kernel32.GetModuleHandleW(null), 0);
        if (hook == 0)
        {
            log($"Shortcuts, failed to watch the keyboard: {Marshal.GetLastPInvokeError()}");
            return;
        }
        while (User32.GetMessageW(out var message, 0, 0, 0) > 0) User32.DispatchMessageW(ref message);
        KeyboardHook.UnhookWindowsHookEx(hook);
    }

    private nint OnKey(int code, nint message, nint data)
    {
        if (code == 0 && IsSwallowed(Marshal.PtrToStructure<KeyboardEvent>(data))) return 1;
        return KeyboardHook.CallNextHookEx(0, code, message, data);
    }

    private bool IsSwallowed(KeyboardEvent key)
    {
        // Shortcuts sent by programs, including our own, keep their meaning.
        if ((key.Flags & InjectedFlag) != 0) return false;
        var match = tracker.Track((int)key.Key, (key.Flags & ReleasedFlag) == 0, GetHeldModifiers());
        if (match.Shortcut is not { } shortcut) return match.IsSwallowed;
        if (!HideFromWindows(shortcut, key)) return false;
        Pressed?.Invoke(shortcut);
        return true;
    }

    // The Start menu, and the change of keyboard layout with Ctrl+Shift, only happen when nothing else is pressed.
    private static bool HideFromWindows(ShellShortcut shortcut, KeyboardEvent key) => shortcut == ShellShortcut.Launcher
        ? Send(InputEvent.Press(UnusedKey), InputEvent.Release(UnusedKey), InputEvent.Release((ushort)key.Key, true))
        : Send(InputEvent.Press(UnusedKey), InputEvent.Release(UnusedKey));

    private static bool Send(params InputEvent[] events) =>
        User32.SendInput((uint)events.Length, events, Marshal.SizeOf<InputEvent>()) == events.Length;

    private static HeldModifiers GetHeldModifiers() =>
        (IsHeld(LeftWindows) || IsHeld(RightWindows) ? HeldModifiers.Windows : 0)
        | (IsHeld(ControlKey) ? HeldModifiers.Control : 0)
        | (IsHeld(ShiftKey) ? HeldModifiers.Shift : 0)
        | (IsHeld(LeftAltKey) ? HeldModifiers.Alt : 0);

    private static bool IsHeld(int key) => (User32.GetAsyncKeyState(key) & 0x8000) != 0;
}
