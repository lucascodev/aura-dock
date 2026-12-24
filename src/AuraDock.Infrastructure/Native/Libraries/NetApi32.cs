using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class NetApi32
{
    [DllImport("netapi32.dll", CharSet = CharSet.Unicode)] public static extern int NetShareEnum(string server, int level, out nint buffer, int maximumLength, out int read, out int total, ref int resume);
    [DllImport("netapi32.dll", CharSet = CharSet.Unicode)] public static extern int NetUserGetInfo(string? server, string name, int level, out nint buffer);
    [DllImport("netapi32.dll", CharSet = CharSet.Unicode)] public static extern int NetUserEnum(string? server, int level, int filter, out nint buffer, int maximumLength, out int read, out int total, ref int resume);
    [DllImport("netapi32.dll", CharSet = CharSet.Unicode)] public static extern int NetGetJoinInformation(string? server, out nint name, out int status);
    [DllImport("netapi32.dll")] public static extern int NetApiBufferFree(nint buffer);
}
