using AuraDock.UseCases.Computer.Switches;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Switches;

public sealed class WindowsNumbers : IWindowsNumbers
{
    private const string CleanupKey = @"Software\Microsoft\Windows\CurrentVersion\StorageSense\Parameters\StoragePolicy";

    // Each cleanup of files has a switch besides the number of days.
    private sealed record Location(string Value, string? Switch, int Default);

    private static readonly Dictionary<WindowsNumber, Location> Locations = new()
    {
        [WindowsNumber.CleanupInterval] = new("2048", null, 0),
        [WindowsNumber.TrashDays] = new("256", "08", 30),
        [WindowsNumber.DownloadDays] = new("512", "32", 0)
    };

    public int Get(WindowsNumber option)
    {
        var location = Locations[option];
        using var key = Registry.CurrentUser.OpenSubKey(CleanupKey);
        if (location.Switch is { } name && key?.GetValue(name) is 0) return 0;
        return key?.GetValue(location.Value) is int value ? value : location.Default;
    }

    public void Set(WindowsNumber option, int value)
    {
        var location = Locations[option];
        using var key = Registry.CurrentUser.CreateSubKey(CleanupKey);
        key.SetValue(location.Value, value, RegistryValueKind.DWord);
        if (location.Switch is { } name) key.SetValue(name, value > 0 ? 1 : 0, RegistryValueKind.DWord);
    }
}
