using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Networking;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class Mpr
{
    [DllImport("mpr.dll", CharSet = CharSet.Unicode)] public static extern int WNetAddConnection3W(nint owner, ref NetworkResource resource, string? password, string? userName, uint flags);
    [DllImport("mpr.dll", CharSet = CharSet.Unicode)] public static extern int WNetCancelConnection2W(string name, uint flags, bool force);
}
