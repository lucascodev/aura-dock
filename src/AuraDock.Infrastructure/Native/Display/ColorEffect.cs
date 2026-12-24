using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Display;

[StructLayout(LayoutKind.Sequential)]
internal struct ColorEffect
{
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 25)] public float[] Matrix;
}
