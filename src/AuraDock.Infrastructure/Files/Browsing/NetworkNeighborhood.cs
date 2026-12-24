using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Networking;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Infrastructure.Files.Browsing;

public sealed class NetworkNeighborhood : INetworkConnections
{
    private const int NetworkFolder = 0x12;
    private const int ShareLevel = 1;
    private const int WholeList = -1;
    private const uint ShareTypeMask = 0xFF;
    private const uint HiddenShare = 0x80000000;
    private const uint DiskResource = 1;
    private const uint AskCredentials = 0x8 | 0x10;
    private const uint ForgetConnection = 0x1;
    private const int Cancelled = 1223;
    private static readonly int[] SignInErrors = [5, 86, 1219, 1326, 1327, 1330, 1331, 1907, 1909];

    public IReadOnlyList<FileItem> FindComputers() => StaThread.RunAsync(ReadNetworkFolder).GetAwaiter().GetResult();

    public IReadOnlyList<FileItem> GetShares(string server)
    {
        var root = server.TrimEnd('\\');
        var resume = 0;
        var result = NetApi32.NetShareEnum(root, ShareLevel, out var buffer, WholeList, out var count, out _, ref resume);
        try
        {
            if (result != 0) throw ToException(result);
            var shares = new List<FileItem>();
            for (var index = 0; index < count; index++)
            {
                var share = Marshal.PtrToStructure<ShareInfo>(buffer + (index * Marshal.SizeOf<ShareInfo>()));
                var isVisibleDisk = (share.Type & ShareTypeMask) == 0 && (share.Type & HiddenShare) == 0;
                if (isVisibleDisk) shares.Add(new FileItem(share.Name, $@"{root}\{share.Name}", true, 0, default) { Detail = share.Remark ?? "" });
            }
            return shares;
        }
        finally
        {
            if (buffer != 0) NetApi32.NetApiBufferFree(buffer);
        }
    }

    public static bool IsSignInError(IOException exception) => SignInErrors.Contains(exception.HResult & 0xFFFF);

    public void OpenMapDriveDialog() =>
        SystemProgram.Open("rundll32.exe", "shell32.dll,SHHelpShortcuts_RunDLL Connect");

    public void DisconnectDrive(string drive)
    {
        var result = Mpr.WNetCancelConnection2W(drive.TrimEnd('\\'), ForgetConnection, false);
        if (result != 0) throw new Win32Exception(result);
    }

    // Windows asks for the user name and password in its own dialog, so they never pass through Aura Dock.
    public async Task SignInAsync(string path)
    {
        var target = LocationPath.IsServer(path) ? $@"{path.TrimEnd('\\')}\IPC$" : GetShareRoot(path);
        var type = LocationPath.IsServer(path) ? 0 : DiskResource;
        var result = await StaThread.RunAsync(() =>
        {
            var resource = new NetworkResource { Type = type, RemoteName = target };
            return Mpr.WNetAddConnection3W(User32.GetForegroundWindow(), ref resource, null, null, AskCredentials);
        });
        if (result is not 0 and not Cancelled) throw new Win32Exception(result);
    }

    // The same source as the Network folder of Explorer, which also lists printers and media devices.
    private static IReadOnlyList<FileItem> ReadNetworkFolder()
    {
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application")!)!;
        var computers = new List<FileItem>();
        var folder = shell.NameSpace(NetworkFolder);
        if (folder is null) return computers;
        foreach (var item in folder.Items())
        {
            string? path = item.Path;
            if (path is not null && path.StartsWith(@"\\", StringComparison.Ordinal)) computers.Add(FileItem.ForLocation((string)item.Name, path, ItemKind.Server, T("Computer")));
        }
        return computers;
    }

    private static string GetShareRoot(string path)
    {
        var parts = path.TrimStart('\\').Split('\\', 3);
        return $@"\\{parts[0]}\{parts[1]}";
    }

    private static Exception ToException(int error) =>
        SignInErrors.Contains(error) ? new UnauthorizedAccessException() : new IOException(new Win32Exception(error).Message);
}
