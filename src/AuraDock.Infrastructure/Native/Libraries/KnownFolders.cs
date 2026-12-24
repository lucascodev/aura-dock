using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class KnownFolders
{
    // The path comes back even when the folder was erased.
    public const uint WithoutChecking = 0x4000;

    [DllImport("shell32.dll")] public static extern int SHGetKnownFolderPath(ref Guid folder, uint flags, nint user, out nint path);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] public static extern int SHSetKnownFolderPath(ref Guid folder, uint flags, nint user, string path);
}
