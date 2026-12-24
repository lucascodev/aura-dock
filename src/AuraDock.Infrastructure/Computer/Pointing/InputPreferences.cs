using AuraDock.Infrastructure.Common.Settings;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Pointing;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Pointing;

public sealed class InputPreferences : IInputPreferences
{
    private const uint SaveAndAnnounce = 0x1 | 0x2;
    private const int SwappedButtonsMetric = 23;
    private const string AccessibilityKey = @"Software\Microsoft\Accessibility";
    private const string PointerSizeValue = "CursorSize";
    private const int SmallestPointer = 32;
    private const int PointerStep = 16;
    private static readonly int[] Accelerated = [6, 10, 1];
    private static readonly int[] Direct = [0, 0, 0];

    public int PointerSpeed
    {
        get => Read(0x70);
        set => User32.SystemParametersInfoW(0x71, 0, value, SaveAndAnnounce);
    }

    public bool PointerAcceleration
    {
        get
        {
            var values = new int[3];
            User32.SystemParametersInfoW(0x03, 0, values, 0);
            return values[2] != 0;
        }
        set => User32.SystemParametersInfoW(0x04, 0, value ? Accelerated : Direct, SaveAndAnnounce);
    }

    public int ScrollLines
    {
        get => Read(0x68);
        set => Write(0x69, value);
    }

    public bool SwapsButtons
    {
        get => User32.GetSystemMetrics(SwappedButtonsMetric) != 0;
        set => Write(0x21, value ? 1 : 0);
    }

    public int KeyRepeatSpeed
    {
        get => Read(0x0A);
        set => Write(0x0B, value);
    }

    public int KeyRepeatDelay
    {
        get => Read(0x16);
        set => Write(0x17, value);
    }

    public int PointerSize
    {
        get
        {
            return UserRegistry.Read(AccessibilityKey, PointerSizeValue) is int size ? size : 1;
        }
        set
        {
            UserRegistry.Write(AccessibilityKey, PointerSizeValue, value);
            // Not documented: Windows itself uses it to change the size, in pixels, without signing out.
            User32.SystemParametersInfoW(0x2029, 0, (nint)(SmallestPointer + PointerStep * (value - 1)), 0x1);
        }
    }

    public bool FindsPointerWithControl
    {
        get => Read(0x101C) != 0;
        set => User32.SystemParametersInfoW(0x101D, 0, value ? 1 : 0, SaveAndAnnounce);
    }

    public bool HidesPointerWhileTyping
    {
        get => Read(0x1020) != 0;
        set => User32.SystemParametersInfoW(0x1021, 0, value ? 1 : 0, SaveAndAnnounce);
    }

    private static int Read(uint action)
    {
        var value = 0;
        User32.SystemParametersInfoW(action, 0, ref value, 0);
        return value;
    }

    private static void Write(uint action, int value) => User32.SystemParametersInfoW(action, (uint)value, (nint)0, SaveAndAnnounce);
}
