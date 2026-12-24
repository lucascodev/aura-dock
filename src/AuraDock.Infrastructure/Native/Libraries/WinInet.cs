using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class WinInet
{
    public const int Refresh = 37;
    public const int SettingsChanged = 39;

    [DllImport("wininet.dll")] public static extern bool InternetSetOptionW(nint session, int option, nint buffer, int length);
}
