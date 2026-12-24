using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Drawing;

namespace AuraDock.Infrastructure.Native.Windowing;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct ThumbnailProperties
{
    public uint Flags;
    public NativeRect Destination;
    public NativeRect Source;
    public byte Opacity;
    public int IsVisible;
    public int UsesClientAreaOnly;
}
