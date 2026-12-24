using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Drawing;

namespace AuraDock.Infrastructure.Native.Windowing;

[StructLayout(LayoutKind.Sequential)]
internal struct WindowMessage
{
    public nint Window;
    public uint Message;
    public nint First;
    public nint Second;
    public uint Time;
    public NativePoint Position;
    public uint Private;
}
