using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class WscApi
{
    [DllImport("wscapi.dll")] public static extern int WscGetSecurityProviderHealth(uint providers, out int health);
}
