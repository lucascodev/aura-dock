using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Windowing;

[StructLayout(LayoutKind.Sequential)]
internal struct WindowPosition
{
    public nint Window;
    public nint Order;
    public int Left;
    public int Top;
    public int Width;
    public int Height;
    public uint Flags;
}
