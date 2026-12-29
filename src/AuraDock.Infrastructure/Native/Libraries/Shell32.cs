using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.ShellObjects;
using AuraDock.Infrastructure.Native.Windowing;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class Shell32
{
    public const int NewAppBar = 0;
    public const int RemoveAppBar = 1;
    public const int QueryAppBarPosition = 2;
    public const int SetAppBarPosition = 3;
    public const uint RecentPath = 3;
    public const uint DefaultFormat = 0xFFFF;
    public const uint CannotFormat = 0xFFFFFFFD;

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] public static extern void SHAddToRecentDocs(uint kind, string path);
    [DllImport("shell32.dll")] public static extern uint SHFormatDrive(nint owner, uint drive, uint format, uint options);
    [DllImport("shell32.dll")] public static extern void SHChangeNotify(int change, uint flags, nint first, nint second);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] public static extern bool SHObjectProperties(nint owner, uint objectType, string objectName, string? page);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    public static extern int SHQueryRecycleBinW(string? root, ref RecycleBinInfo info);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    public static extern int SHEmptyRecycleBinW(nint window, string? root, uint flags);

    [DllImport("shell32.dll")]
    public static extern nint SHAppBarMessage(int message, ref AppBarData data);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
    public static extern void SHCreateItemFromParsingName(string path, nint context, ref Guid interfaceId, [MarshalAs(UnmanagedType.Interface)] out IShellItemImageFactory item);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
    public static extern void SHCreateItemFromParsingName(string path, nint context, ref Guid interfaceId, [MarshalAs(UnmanagedType.Interface)] out IShellItem item);
}
