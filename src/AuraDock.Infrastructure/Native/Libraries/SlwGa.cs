using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class SlwGa
{
    [DllImport("slwga.dll")] public static extern int SLIsGenuineLocal(ref Guid application, out int state, nint options);
}
