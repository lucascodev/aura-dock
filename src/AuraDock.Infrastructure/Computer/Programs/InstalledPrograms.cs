using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using AuraDock.UseCases.Computer.Programs;
using Microsoft.Win32;
using Windows.ApplicationModel;
using Windows.Management.Deployment;

namespace AuraDock.Infrastructure.Computer.Programs;

public sealed class InstalledPrograms : IInstalledPrograms
{
    private const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall";

    public Task<IReadOnlyList<InstalledProgram>> GetAllAsync() => Task.Run(() =>
    {
        var programs = ReadRegistry(RegistryHive.LocalMachine, RegistryView.Registry64)
            .Concat(ReadRegistry(RegistryHive.LocalMachine, RegistryView.Registry32))
            .Concat(ReadRegistry(RegistryHive.CurrentUser, RegistryView.Default))
            .Concat(ReadStoreApps())
            .DistinctBy(program => (program.Name, program.UninstallCommand))
            .OrderBy(program => program.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
        return (IReadOnlyList<InstalledProgram>)programs;
    });

    public async Task UninstallAsync(InstalledProgram program)
    {
        if (program.IsStoreApp)
        {
            var result = await new PackageManager().RemovePackageAsync(program.Id);
            if (result.ExtendedErrorCode is { } error) throw new IOException(T($"Windows did not remove this app: {error.Message}"));
            return;
        }
        var (file, arguments) = UninstallCommand.Parse(program.UninstallCommand);
        using var process = Process.Start(new ProcessStartInfo(file, arguments) { UseShellExecute = true });
        if (process is not null) await process.WaitForExitAsync();
    }

    private static List<InstalledProgram> ReadRegistry(RegistryHive hive, RegistryView view)
    {
        using var root = RegistryKey.OpenBaseKey(hive, view);
        using var list = root.OpenSubKey(UninstallKey);
        if (list is null) return [];
        var programs = new List<InstalledProgram>();
        foreach (var id in list.GetSubKeyNames())
        {
            using var key = list.OpenSubKey(id);
            if (key is not null && ToProgram(id, key) is { } program) programs.Add(program);
        }
        return programs;
    }

    private static InstalledProgram? ToProgram(string id, RegistryKey key)
    {
        var name = key.GetValue("DisplayName")?.ToString()?.Trim();
        var command = key.GetValue("UninstallString")?.ToString()?.Trim();
        var isHidden = key.GetValue("SystemComponent") is 1 || key.GetValue("ParentKeyName") is not null;
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(command) || isHidden) return null;
        var kilobytes = key.GetValue("EstimatedSize") is int size ? size : 0;
        return new InstalledProgram(id, name, key.GetValue("Publisher")?.ToString() ?? "", kilobytes * 1024L, ToDate(key.GetValue("InstallDate")?.ToString()), false, command);
    }

    private static IEnumerable<InstalledProgram> ReadStoreApps()
    {
        try
        {
            return new PackageManager().FindPackagesForUser("")
                .Where(package => !package.IsFramework && !package.IsResourcePackage && package.SignatureKind == PackageSignatureKind.Store)
                .Select(ToProgram)
                .OfType<InstalledProgram>()
                .ToList();
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    private static InstalledProgram? ToProgram(Package package)
    {
        try
        {
            var name = package.DisplayName;
            return string.IsNullOrWhiteSpace(name) ? null : new InstalledProgram(package.Id.FullName, name, package.PublisherDisplayName, 0, DateOnly.FromDateTime(package.InstalledDate.LocalDateTime), true, package.Id.FullName);
        }
        catch (Exception exception) when (exception is COMException or FileNotFoundException or ArgumentException)
        {
            // A damaged package has no readable name.
            return null;
        }
    }

    private static DateOnly? ToDate(string? text) =>
        DateOnly.TryParseExact(text, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;
}
