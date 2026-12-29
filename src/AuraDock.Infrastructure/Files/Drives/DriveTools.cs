using System.Text;
using AuraDock.Domain.Files.Drives;
using AuraDock.Domain.Files.Places;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Files.Drives;

namespace AuraDock.Infrastructure.Files.Drives;

public sealed class DriveTools : IDriveTools
{
    private const int ComputerFolder = 0x11;

    public DriveOptions GetOptions(string path)
    {
        if (!LocationPath.IsDrive(path)) return DriveOptions.None;
        return DriveOptions.For(GetKind(new DriveInfo(path).DriveType), LocationPath.IsInside(Environment.SystemDirectory, path));
    }

    public string GetLabel(string drive) => new DriveInfo(drive).VolumeLabel;

    public async Task RenameAsync(string drive, string label)
    {
        try
        {
            await Task.Run(() => new DriveInfo(drive).VolumeLabel = label);
        }
        catch (UnauthorizedAccessException)
        {
            // Windows only lets an administrator rename an internal drive.
            await RenameElevatedAsync(drive, label);
        }
    }

    public async Task FormatAsync(string drive)
    {
        if (!GetOptions(drive).CanFormat) throw new IOException(T("Windows cannot format this drive."));
        var owner = User32.GetForegroundWindow();
        // Closing Aura Dock in the middle would leave the drive without a file system.
        var result = await StaThread.RunAsync(() => Shell32.SHFormatDrive(owner, GetNumber(drive), Shell32.DefaultFormat, 0), true);
        if (result == Shell32.CannotFormat) throw new IOException(T("Windows cannot format this drive."));
    }

    public void Eject(string drive)
    {
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application")!)!;
        shell.NameSpace(ComputerFolder).ParseName(drive).InvokeVerb("Eject");
    }

    // The label goes encoded, so that no character of it changes the command.
    private static async Task RenameElevatedAsync(string drive, string label)
    {
        var encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(label));
        var script = $"Set-Volume -DriveLetter {drive[0]} -NewFileSystemLabel ([Text.Encoding]::Unicode.GetString([Convert]::FromBase64String('{encoded}')))";
        try
        {
            await Elevation.RunScriptAsync(script, T("Windows did not accept this name for the drive."));
        }
        catch (InvalidOperationException exception)
        {
            throw new IOException(exception.Message, exception);
        }
    }

    // For Windows, A is zero.
    private static uint GetNumber(string drive) => (uint)(char.ToUpperInvariant(drive[0]) - 'A');

    private static DriveKind GetKind(DriveType type) => type switch
    {
        DriveType.Fixed => DriveKind.Fixed,
        DriveType.Removable => DriveKind.Removable,
        DriveType.CDRom => DriveKind.Disc,
        _ => DriveKind.Other
    };
}
