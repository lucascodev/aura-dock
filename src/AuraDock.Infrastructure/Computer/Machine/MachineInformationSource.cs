using AuraDock.Infrastructure.Common.Settings;
using AuraDock.Infrastructure.Tasks;
using AuraDock.UseCases.Computer.Machine;
using AuraDock.UseCases.Storage.Analysis;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Machine;

public sealed class MachineInformationSource : IMachineInformationSource
{
    private const string ProcessorKey = @"HARDWARE\DESCRIPTION\System\CentralProcessor\0";
    private const string FirmwareKey = @"HARDWARE\DESCRIPTION\System\BIOS";
    private const string WindowsKey = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion";
    private const int FirstWindows11Build = 22000;

    public MachineInformation Read() => new(
        Environment.MachineName,
        ReadModel(),
        Read(ProcessorKey, "ProcessorNameString").Trim(),
        Environment.ProcessorCount,
        PhysicalMemory.Read().Total,
        GraphicsAdapters.GetNames(),
        ReadWindowsName(),
        $"{Read(WindowsKey, "DisplayVersion")} (compilação {Read(WindowsKey, "CurrentBuild")}.{Read(WindowsKey, "UBR")})",
        TimeSpan.FromMilliseconds(Environment.TickCount64),
        ReadDrives());

    private static string ReadModel()
    {
        var product = Read(FirmwareKey, "SystemProductName");
        var isPlaceholder = product.Length == 0 || product.Contains("System Product", StringComparison.OrdinalIgnoreCase) || product.Contains("O.E.M", StringComparison.OrdinalIgnoreCase);
        return isPlaceholder ? $"{Read(FirmwareKey, "BaseBoardManufacturer")} {Read(FirmwareKey, "BaseBoardProduct")}".Trim() : product;
    }

    private static string ReadWindowsName()
    {
        _ = int.TryParse(Read(WindowsKey, "CurrentBuild"), out var build);
        var edition = Read(WindowsKey, "EditionID") switch
        {
            "Core" or "CoreSingleLanguage" => "Home",
            "Professional" => "Pro",
            var other => other
        };
        // The registry still reports "Windows 10" on Windows 11.
        return $"Windows {(build >= FirstWindows11Build ? "11" : "10")} {edition}";
    }

    private static List<StorageDrive> ReadDrives() => DriveInfo.GetDrives()
        .Where(drive => drive is { IsReady: true, DriveType: DriveType.Fixed })
        .Select(drive => new StorageDrive(
            string.IsNullOrWhiteSpace(drive.VolumeLabel) ? $"Disco {drive.Name.TrimEnd('\\')}" : $"{drive.VolumeLabel} ({drive.Name.TrimEnd('\\')})",
            drive.TotalSize,
            drive.AvailableFreeSpace))
        .ToList();

    private static string Read(string path, string name)
    {
        return MachineRegistry.Read(path, name)?.ToString() ?? "";
    }
}
