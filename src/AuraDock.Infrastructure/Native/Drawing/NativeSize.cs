using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Drawing;

[StructLayout(LayoutKind.Sequential)]
internal struct NativeSize
{
    public int Width;
    public int Height;
}
