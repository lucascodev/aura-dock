namespace AuraDock.UseCases.Computer.Machine;

public interface ISystemMaintenance
{
    ComputerName GetName();
    // Null when Windows does not tell.
    bool? IsActivated();
    // Null in editions that cannot be controlled from another computer.
    bool? AcceptsRemoteDesktop();
    bool ClearClipboardHistory();
    void OpenRestorePoints();
    // These ask for permission of an administrator.
    Task RenameAsync(string name);
    Task AcceptRemoteDesktopAsync(bool isAccepted);
    Task CreateRestorePointAsync();
    Task RestartToRecoveryAsync();
    Task RestartToFirmwareAsync();
}
