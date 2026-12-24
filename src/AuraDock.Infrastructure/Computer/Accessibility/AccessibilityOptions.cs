using System.ComponentModel;
using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Native.Keys;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Accessibility;

namespace AuraDock.Infrastructure.Computer.Accessibility;

public sealed class AccessibilityOptions : IAccessibilityOptions
{
    private const uint SaveAndAnnounce = 0x1 | 0x2;
    private const uint ShortSize = 8;
    private const uint FilterKeysAction = 0x32;
    private const uint ToggleKeysAction = 0x34;
    private const uint StickyKeysAction = 0x3A;

    public bool Animations
    {
        get => Read(0x1042) != 0;
        set => Write(0x1043, value ? 1 : 0);
    }

    public int NotificationSeconds
    {
        get => Read(0x2016);
        set => Write(0x2017, value);
    }

    public int CaretWidth
    {
        get => Read(0x2006);
        set => Write(0x2007, value);
    }

    public bool StickyKeys
    {
        get => HasFlag(StickyKeysAction, KeyAssistance.IsOn);
        set => SetFlag(StickyKeysAction, KeyAssistance.IsOn, value);
    }

    public bool StickyKeysShortcut
    {
        get => HasFlag(StickyKeysAction, KeyAssistance.HasShortcut);
        set => SetFlag(StickyKeysAction, KeyAssistance.HasShortcut, value);
    }

    public bool FilterKeys
    {
        get => HasFlag(FilterKeysAction, KeyAssistance.IsOn);
        set => SetFlag(FilterKeysAction, KeyAssistance.IsOn, value);
    }

    public bool FilterKeysShortcut
    {
        get => HasFlag(FilterKeysAction, KeyAssistance.HasShortcut);
        set => SetFlag(FilterKeysAction, KeyAssistance.HasShortcut, value);
    }

    public bool ToggleKeysSound
    {
        get => HasFlag(ToggleKeysAction, KeyAssistance.IsOn);
        set => SetFlag(ToggleKeysAction, KeyAssistance.IsOn, value);
    }

    public void Open(AccessibilityTool tool)
    {
        var program = tool switch
        {
            AccessibilityTool.Magnifier => "magnify.exe",
            AccessibilityTool.Narrator => "narrator.exe",
            _ => "osk.exe"
        };
        SystemProgram.Open(program);
    }

    private static bool HasFlag(uint action, uint flag) => (ReadKeys(action).Flags & flag) != 0;

    private static void SetFlag(uint action, uint flag, bool isOn)
    {
        var keys = ReadKeys(action);
        keys.Flags = isOn ? keys.Flags | flag : keys.Flags & ~flag;
        // The action that writes always follows the one that reads.
        if (!User32.SystemParametersInfoW(action + 1, keys.Size, ref keys, SaveAndAnnounce)) throw new Win32Exception();
    }

    private static KeyAssistance ReadKeys(uint action)
    {
        var keys = new KeyAssistance { Size = action == FilterKeysAction ? (uint)Marshal.SizeOf<KeyAssistance>() : ShortSize };
        if (!User32.SystemParametersInfoW(action, keys.Size, ref keys, 0)) throw new Win32Exception();
        return keys;
    }

    private static int Read(uint action)
    {
        var value = 0;
        User32.SystemParametersInfoW(action, 0, ref value, 0);
        return value;
    }

    private static void Write(uint action, int value)
    {
        if (!User32.SystemParametersInfoW(action, 0, (nint)value, SaveAndAnnounce)) throw new Win32Exception();
    }
}
