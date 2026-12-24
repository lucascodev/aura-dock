using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Windowing;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct BlurBehind
{
    public uint Flags;
    public int IsEnabled;
    public nint Region;
    public int TransitionsOnMaximized;
}
