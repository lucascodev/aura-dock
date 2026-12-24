using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Drawing;

[StructLayout(LayoutKind.Sequential)]
internal struct BitmapHeader
{
    public int Length;
    public int Width;
    public int Height;
    public short Planes;
    public short BitCount;
    public int Compression;
    public int ImageSize;
    public int HorizontalResolution;
    public int VerticalResolution;
    public int ColorsUsed;
    public int ColorsImportant;
    public int FirstColor;
}
