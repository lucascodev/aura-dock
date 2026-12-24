using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Common.Settings;
using AuraDock.UseCases.Computer.Developer;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Developer;

public sealed class DeveloperOptions : IDeveloperOptions
{
    private const string ModeKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\AppModelUnlock";
    private const string ModeValue = "AllowDevelopmentWithoutDevLicense";
    private const string FilesKey = @"SYSTEM\CurrentControlSet\Control\FileSystem";
    private const string PathsValue = "LongPathsEnabled";
    private const string SudoKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Sudo";
    private const string ScriptsKey = @"Software\Microsoft\PowerShell\1\ShellIds\Microsoft.PowerShell";
    private const string ScriptsValue = "ExecutionPolicy";
    private static string Problem => T("The option could not be changed.");
    private static readonly string[] OpenPolicies = ["RemoteSigned", "Unrestricted", "Bypass"];

    public bool? Get(DeveloperOption option) => option switch
    {
        DeveloperOption.DeveloperMode => IsOn(ModeKey, ModeValue),
        DeveloperOption.LongPaths => IsOn(FilesKey, PathsValue),
        DeveloperOption.Sudo => File.Exists(Path.Combine(Environment.SystemDirectory, "sudo.exe")) ? IsOn(SudoKey, "Enabled") : null,
        _ => AcceptsLocalScripts()
    };

    public Task SetAsync(DeveloperOption option, bool isOn) => option switch
    {
        DeveloperOption.DeveloperMode => WriteAsync(ModeKey, ModeValue, isOn),
        DeveloperOption.LongPaths => WriteAsync(FilesKey, PathsValue, isOn),
        DeveloperOption.Sudo => Elevation.RunAsync("sudo.exe", $"config --enable {(isOn ? "normal" : "disable")}", Problem),
        _ => Task.Run(() => AcceptLocalScripts(isOn))
    };

    public void OpenEnvironmentVariables() =>
        SystemProgram.Open("rundll32.exe", "sysdm.cpl,EditEnvironmentVariables");

    private static bool IsOn(string name, string value)
    {
        return MachineRegistry.Read(name, value) is int and not 0;
    }

    private static Task WriteAsync(string name, string value, bool isOn) => Elevation.RunScriptAsync(
        $"if (-not (Test-Path 'HKLM:\\{name}')) {{ New-Item -Path 'HKLM:\\{name}' -Force | Out-Null }}; Set-ItemProperty -Path 'HKLM:\\{name}' -Name {value} -Value {(isOn ? 1 : 0)} -Type DWord",
        Problem);

    private static bool AcceptsLocalScripts()
    {
        using var key = Registry.CurrentUser.OpenSubKey(ScriptsKey);
        return OpenPolicies.Contains(key?.GetValue(ScriptsValue) as string, StringComparer.OrdinalIgnoreCase);
    }

    // Scripts from the internet still need a signature.
    private static void AcceptLocalScripts(bool isOn)
    {
        using var key = Registry.CurrentUser.CreateSubKey(ScriptsKey);
        if (isOn) key.SetValue(ScriptsValue, "RemoteSigned");
        else key.DeleteValue(ScriptsValue, false);
    }
}
