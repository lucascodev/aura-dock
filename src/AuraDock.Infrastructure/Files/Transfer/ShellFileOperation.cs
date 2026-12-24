using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.ShellObjects;

namespace AuraDock.Infrastructure.Files.Transfer;

internal static class ShellFileOperation
{
    public const uint Move = 1;
    public const uint Copy = 2;
    public const uint Delete = 3;
    public const ushort AllowUndo = 0x40;
    public const ushort NoConfirmation = 0x10;
    public const ushort RenameOnCollision = 0x8;
    public const ushort WarnBeforePermanentDelete = 0x4000;
    private const int Cancelled = 1223;

    public static void Run(uint function, IEnumerable<string> paths, string? destination, ushort flags)
    {
        // The shell expects lists of paths that end with two null characters.
        var operation = new FileOperation
        {
            Function = function,
            From = string.Join('\0', paths) + "\0\0",
            To = destination is null ? null : destination + "\0\0",
            Flags = flags
        };
        var result = Shell32.SHFileOperationW(ref operation);
        if (result is not 0 and not Cancelled && !operation.WasAborted) throw new IOException(T("Windows did not finish the operation. One of the items may be in use or protected."));
    }
}
