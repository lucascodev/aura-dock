using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native;

internal static class NativeText
{
    public static string Read(nint text) => Marshal.PtrToStringUni(text) ?? "";
}
