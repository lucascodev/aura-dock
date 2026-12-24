using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Drawing;

namespace AuraDock.Infrastructure.Native.Windowing;

[StructLayout(LayoutKind.Sequential)]
internal struct TitleBarInfo
{
    public int Size;
    public NativeRect Bounds;
    public uint TitleState;
    public uint ReservedState;
    public uint MinimizeState;
    public uint MaximizeState;
    public uint HelpState;
    public uint CloseState;
}
