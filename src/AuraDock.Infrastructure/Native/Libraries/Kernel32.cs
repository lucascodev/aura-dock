using System.Runtime.InteropServices;
using System.Text;
using AuraDock.Infrastructure.Native.Processes;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class Kernel32
{
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern int GetLocaleInfoW(uint locale, uint type, StringBuilder text, int capacity);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] public static extern bool SetLocaleInfoW(uint locale, uint type, string text);
    public const uint QueryInformation = 0x0400;
    public const uint QueryLimitedInformation = 0x1000;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern nint GetModuleHandleW(string? name);
    [DllImport("kernel32.dll")] public static extern nint OpenProcess(uint access, bool inherit, uint processId);
    [DllImport("kernel32.dll")] public static extern bool GetSystemTimes(out long idle, out long kernel, out long user);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern bool GetDiskFreeSpaceExW(string folder, out long available, out long total, out long free);
    [DllImport("kernel32.dll")] public static extern bool GlobalMemoryStatusEx(ref MemoryStatus status);
    [DllImport("kernel32.dll")] public static extern bool CloseHandle(nint handle);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern bool QueryFullProcessImageNameW(nint process, uint flags, StringBuilder path, ref uint length);
}
