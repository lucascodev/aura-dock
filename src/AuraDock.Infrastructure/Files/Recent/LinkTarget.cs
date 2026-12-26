using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using AuraDock.Infrastructure.Native.ShellObjects;

namespace AuraDock.Infrastructure.Files.Recent;

internal static class LinkTarget
{
    private const int LongestPath = 1024;
    // As it was written, without looking for a file that was moved.
    private const uint RawPath = 4;

    // Null for a link to something that is not in a disk, such as a page of the settings.
    public static string? Read(string link)
    {
        var shell = new ShellLink();
        try
        {
            ((IPersistFile)shell).Load(link, 0);
            var path = new char[LongestPath];
            if (((IShellLink)shell).GetPath(path, path.Length, 0, RawPath) != 0) return null;
            return Environment.ExpandEnvironmentVariables(new string(path, 0, Array.IndexOf(path, '\0')));
        }
        catch (Exception exception) when (exception is COMException or IOException or UnauthorizedAccessException)
        {
            // Damaged, or removed by Windows during the reading.
            return null;
        }
        finally
        {
            Marshal.FinalReleaseComObject(shell);
        }
    }
}
