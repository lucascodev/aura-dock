using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Display;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
internal struct DisplayScaleInfo
{
    public DisplayRequest Request;
    public int Smallest;
    public int Current;
    public int Largest;
}
