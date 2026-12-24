using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Display;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
internal struct DisplayScaleState
{
    public DisplayRequest Request;
    public int Step;
}
