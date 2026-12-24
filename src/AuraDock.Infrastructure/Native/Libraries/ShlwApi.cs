using System.Runtime.InteropServices;
using System.Text;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class ShlwApi
{
    [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)] public static extern int SHLoadIndirectString(string source, StringBuilder text, uint capacity, nint reserved);
}
