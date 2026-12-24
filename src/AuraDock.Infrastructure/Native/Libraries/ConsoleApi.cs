using System.Runtime.InteropServices;
using System.Text;
using AuraDock.Infrastructure.Native.Processes;
using Microsoft.Win32.SafeHandles;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class ConsoleApi
{
    public const nint PseudoConsoleAttribute = 0x00020016;
    public const uint ExtendedStartup = 0x00080000;
    public const uint UnicodeEnvironment = 0x00000400;
    public const int UsesStandardHandles = 0x100;
    public const uint Forever = 0xFFFFFFFF;

    [DllImport("kernel32.dll", SetLastError = true)] public static extern bool CreatePipe(out SafeFileHandle read, out SafeFileHandle write, nint attributes, uint size);
    [DllImport("kernel32.dll")] public static extern int CreatePseudoConsole(ConsoleSize size, SafeFileHandle input, SafeFileHandle output, uint flags, out nint console);
    [DllImport("kernel32.dll")] public static extern int ResizePseudoConsole(nint console, ConsoleSize size);
    [DllImport("kernel32.dll")] public static extern void ClosePseudoConsole(nint console);
    [DllImport("kernel32.dll", SetLastError = true)] public static extern bool InitializeProcThreadAttributeList(nint list, int count, int flags, ref nint size);
    [DllImport("kernel32.dll", SetLastError = true)] public static extern bool UpdateProcThreadAttribute(nint list, uint flags, nint attribute, nint value, nint size, nint previous, nint returned);
    [DllImport("kernel32.dll")] public static extern void DeleteProcThreadAttributeList(nint list);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] public static extern bool CreateProcessW(string? application, StringBuilder commandLine, nint processAttributes, nint threadAttributes, bool inheritHandles, uint flags, nint environment, string? folder, ref ExtendedStartupInfo startup, out ProcessInformation information);
    [DllImport("kernel32.dll")] public static extern uint WaitForSingleObject(nint handle, uint milliseconds);
    [DllImport("kernel32.dll")] public static extern bool GetExitCodeProcess(nint process, out int code);
}
