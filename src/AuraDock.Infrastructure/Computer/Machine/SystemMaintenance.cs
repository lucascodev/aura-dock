using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Common.Settings;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Machine;
using Microsoft.Win32;
using Windows.ApplicationModel.DataTransfer;

namespace AuraDock.Infrastructure.Computer.Machine;

public sealed class SystemMaintenance : ISystemMaintenance
{
    private const string PendingNameKey = @"SYSTEM\CurrentControlSet\Control\ComputerName\ComputerName";
    private const string RemoteKey = @"SYSTEM\CurrentControlSet\Control\Terminal Server";
    private const string EditionKey = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion";
    private const string RemoteValue = "fDenyTSConnections";
    // The name of the group changes with the language, and this code does not.
    private const string RemoteFirewallGroup = "@FirewallAPI.dll,-28752";
    private static readonly Guid WindowsApplication = new("55C92734-D682-4D71-983E-D6EC3F16059F");

    public ComputerName GetName()
    {
        using var key = Registry.LocalMachine.OpenSubKey(PendingNameKey);
        return new ComputerName(Environment.MachineName, key?.GetValue("ComputerName") as string ?? "");
    }

    public bool? IsActivated()
    {
        var application = WindowsApplication;
        return SlwGa.SLIsGenuineLocal(ref application, out var state, 0) == 0 ? state == 0 : null;
    }

    public bool? AcceptsRemoteDesktop()
    {
        using var edition = Registry.LocalMachine.OpenSubKey(EditionKey);
        if (edition?.GetValue("EditionID") is not string name || name.StartsWith("Core", StringComparison.OrdinalIgnoreCase)) return null;
        return MachineRegistry.Read(RemoteKey, RemoteValue) is 0;
    }

    public bool ClearClipboardHistory() => Clipboard.ClearHistory();

    public void OpenRestorePoints() => SystemProgram.Open("rstrui.exe");

    public Task RenameAsync(string name)
    {
        if (ComputerName.FindProblem(name) is { } problem) throw new InvalidOperationException(problem);
        return Elevation.RunScriptAsync($"Rename-Computer -NewName '{name}' -Force", T("Windows did not accept this name."));
    }

    public Task AcceptRemoteDesktopAsync(bool isAccepted) => Elevation.RunScriptAsync(
        $"Set-ItemProperty -Path 'HKLM:\\{RemoteKey}' -Name {RemoteValue} -Value {(isAccepted ? 0 : 1)}; {(isAccepted ? "Enable" : "Disable")}-NetFirewallRule -Group '{RemoteFirewallGroup}'",
        T("Remote desktop could not be changed."));

    public Task CreateRestorePointAsync() => Elevation.RunScriptAsync(
        "Checkpoint-Computer -Description 'Aura Dock' -RestorePointType MODIFY_SETTINGS",
        T("The point was not created. Check that System Protection is turned on for disk C."));

    public Task RestartToRecoveryAsync() => Elevation.RunAsync("shutdown.exe", "/r /o /t 0", T("The PC could not restart in the advanced options."));

    public Task RestartToFirmwareAsync() => Elevation.RunAsync("shutdown.exe", "/r /fw /t 0", T("This PC does not allow the BIOS to be opened from here."));
}
