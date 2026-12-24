using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Display;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
internal struct DisplayColorState
{
    public DisplayRequest Request;
    public uint IsEnabled;
}
