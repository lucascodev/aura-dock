using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Drawing;

namespace AuraDock.Infrastructure.Native.Windowing;

[StructLayout(LayoutKind.Sequential)]
internal struct AppBarData
{
    public int Length;
    public nint Window;
    public int CallbackMessage;
    public int Edge;
    public NativeRect Bounds;
    public nint Parameter;
}
