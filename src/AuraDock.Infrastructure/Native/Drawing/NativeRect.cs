using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Drawing;

[StructLayout(LayoutKind.Sequential)]
internal struct NativeRect
{
    public int Left;
    public int Top;
    public int Right;
    public int Bottom;
}
