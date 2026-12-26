using AuraDock.Infrastructure.Common.Settings;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Files.Recent;

// The person can turn the recent files off in the settings of Windows or in the options of the Explorer, and a company for everyone.
public static class RecentSetting
{
    private const string Explorer = @"Software\Microsoft\Windows\CurrentVersion\Explorer";
    private const string Policies = @"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer";

    public static bool IsOn() => IsOn(UserRegistry.Read, ReadMachine);

    public static bool IsOn(Func<string, string, object?> readUser, Func<string, string, object?> readMachine) =>
        readUser(Explorer + @"\Advanced", "Start_TrackDocs") is not 0
        && readUser(Explorer, "ShowRecent") is not 0
        && !IsForbidden(readUser)
        && !IsForbidden(readMachine);

    private static bool IsForbidden(Func<string, string, object?> read) => read(Policies, "NoRecentDocsHistory") is 1;

    private static object? ReadMachine(string key, string name)
    {
        using var opened = Registry.LocalMachine.OpenSubKey(key);
        return opened?.GetValue(name);
    }
}
