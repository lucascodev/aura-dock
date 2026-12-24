using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Drawing;

[StructLayout(LayoutKind.Sequential)]
internal struct NativePoint
{
    public int X;
    public int Y;
}
