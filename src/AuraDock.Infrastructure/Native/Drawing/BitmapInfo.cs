using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Drawing;

[StructLayout(LayoutKind.Sequential)]
internal struct BitmapInfo
{
    public int Type;
    public int Width;
    public int Height;
    public int RowBytes;
    public ushort Planes;
    public ushort BitsPerPixel;
    public nint Bits;
}
