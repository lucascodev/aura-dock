using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Keys;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class InputDll
{
    public const uint Uninstall = 0x1;

    [DllImport("input.dll", CharSet = CharSet.Unicode)] public static extern uint EnumEnabledLayoutOrTip(string? user, string? system, string? software, [In, Out] LayoutProfile[]? profiles, uint count);
    [DllImport("input.dll", CharSet = CharSet.Unicode)] public static extern bool InstallLayoutOrTip(string id, uint flags);
    [DllImport("input.dll", CharSet = CharSet.Unicode)] public static extern bool SetDefaultLayoutOrTip(string id, uint flags);
}
