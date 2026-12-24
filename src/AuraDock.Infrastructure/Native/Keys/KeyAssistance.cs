using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Keys;

// Sticky keys and toggle keys only use the first two fields.
[StructLayout(LayoutKind.Sequential)]
internal struct KeyAssistance
{
    public const uint IsOn = 0x1;
    public const uint HasShortcut = 0x4;

    public uint Size;
    public uint Flags;
    public uint Wait;
    public uint Delay;
    public uint Repeat;
    public uint Bounce;
}
