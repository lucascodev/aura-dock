using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files;
using AuraDock.Infrastructure.Common.Settings;
using AuraDock.UseCases.Common.Formatting;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Files.Browsing;

public sealed class DriveCatalog
{
    public IReadOnlyList<Place> GetPlaces() => GetDrives().Select(drive => new Place(GetName(drive), drive.Name, GetPlaceKind(drive))).ToList();

    public IReadOnlyList<FileItem> GetItems() => GetDrives().Select(ToItem).ToList();

    public IReadOnlyList<FileItem> GetNetworkItems() => GetDrives().Where(IsNetwork).Select(ToItem).ToList();

    // Asking a network drive whether it is ready blocks for several seconds when its server is off.
    private static IEnumerable<DriveInfo> GetDrives() => DriveInfo.GetDrives().Where(drive => IsNetwork(drive) || drive.IsReady);

    private static FileItem ToItem(DriveInfo drive) => IsNetwork(drive)
        ? FileItem.ForLocation(GetName(drive), drive.Name, ItemKind.NetworkDrive, T("Network drive"))
        : FileItem.ForLocation(GetName(drive), drive.Name, ItemKind.Drive, T($"{FileSizeFormatter.Format(drive.AvailableFreeSpace)} free of {FileSizeFormatter.Format(drive.TotalSize)}"));

    private static PlaceKind GetPlaceKind(DriveInfo drive) => drive.DriveType switch
    {
        DriveType.Network => PlaceKind.NetworkDrive,
        DriveType.Removable or DriveType.CDRom => PlaceKind.RemovableDrive,
        _ => PlaceKind.Drive
    };

    private static string GetName(DriveInfo drive)
    {
        var letter = drive.Name.TrimEnd('\\');
        if (IsNetwork(drive)) return GetRemotePath(letter) is { Length: > 0 } remote ? $"{LocationPath.GetName(remote)} ({letter})" : T($"Network ({letter})");
        return string.IsNullOrWhiteSpace(drive.VolumeLabel) ? T($"Disk ({letter})") : $"{drive.VolumeLabel} ({letter})";
    }

    private static string? GetRemotePath(string letter)
    {
        return UserRegistry.Read($@"Network\{letter.TrimEnd(':')}", "RemotePath")?.ToString();
    }

    private static bool IsNetwork(DriveInfo drive) => drive.DriveType == DriveType.Network;
}
