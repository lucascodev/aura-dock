using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Machine;

namespace AuraDock.Desktop.Features.Preferences.General;

internal sealed class MaintenanceRows(ISystemMaintenance maintenance, Action<string> openWindowsPage, ShellTheme theme, Window owner)
{
    private string lastPoint = "";

    public PreferenceRow CreateIdentity() => new LiveRows(T("Computer name and activation"), ReadIdentityAsync);

    public PreferenceRow CreateRemoteDesktop() => new SwitchRow(
        T("Remote desktop"),
        () => Task.Run(maintenance.AcceptsRemoteDesktop),
        AcceptRemoteDesktopAsync,
        T("Allows this PC to be controlled from another one. Requires administrator."));

    public PreferenceRow CreateClipboard() => new ActionRow(T("Clear the clipboard history"), T("Clear"), () =>
    {
        if (!maintenance.ClearClipboardHistory()) throw new InvalidOperationException(T("The history could not be cleared. Check that it is turned on."));
        return Task.CompletedTask;
    }, T("The pinned items stay."));

    public IReadOnlyList<PreferenceRow> CreateRecovery() =>
    [
        new HeadingRow(T("Recovery")),
        new LiveRows(T("Create a restore point"), ReadRestoreAsync),
        new ActionRow(T("Restart in the advanced options"), T("Restart"), () => RestartAsync(T("Restart now in the advanced options?"), maintenance.RestartToRecoveryAsync), T("Safe mode, repair and command line. Requires administrator.")),
        new ActionRow(T("Restart in the BIOS"), T("Restart"), () => RestartAsync(T("Restart now and open the BIOS?"), maintenance.RestartToFirmwareAsync), T("Requires administrator.")),
        new ActionRow(T("Reset the PC to its factory state"), "Windows ↗", () =>
        {
            openWindowsPage("recovery");
            return Task.CompletedTask;
        })
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadIdentityAsync(Action refresh)
    {
        var (name, isActivated) = await Task.Run(() => (maintenance.GetName(), maintenance.IsActivated()));
        return
        [
            new ActionRow(name.Current, T("Rename"), () => RenameAsync(name, refresh), name.WaitsForRestart ? T($"Becomes {name.Pending} when the PC restarts.") : T("Name of the computer on the network.")),
            new ActionRow(T("Windows activation"), "Windows ↗", () =>
            {
                openWindowsPage("activation");
                return Task.CompletedTask;
            }, isActivated switch
            {
                true => T("Activated"),
                false => T("Not activated"),
                _ => T("Could not be read")
            })
        ];
    }

    private async Task<IReadOnlyList<PreferenceRow>> ReadRestoreAsync(Action refresh)
    {
        await Task.CompletedTask;
        return
        [
            new ActionRow(T("Create a restore point"), T("Create"), async () =>
            {
                await maintenance.CreateRestorePointAsync();
                lastPoint = T("Request accepted. See the point in Go back to an earlier point.");
                refresh();
            }, lastPoint.Length > 0 ? lastPoint : T("Windows keeps at most one a day made this way. Requires administrator.")),
            ActionRow.Open(T("Go back to an earlier point"), maintenance.OpenRestorePoints, T("Opens System Restore."))
        ];
    }

    private async Task RenameAsync(ComputerName name, Action refresh)
    {
        var prompt = new TextPromptWindow(T("Rename the PC"), name.WaitsForRestart ? name.Pending : name.Current, theme, T("Up to 15 letters, numbers or hyphens")) { Owner = owner };
        if (prompt.ShowDialog() != true || prompt.Value == name.Current) return;
        await maintenance.RenameAsync(prompt.Value);
        refresh();
    }

    private async Task AcceptRemoteDesktopAsync(bool isAccepted)
    {
        var warning = T("Turn on remote desktop?\n\nWhoever has the user name and password of an administrator will be able to control this PC over the network. Use a strong password.");
        if (isAccepted && !Confirmation.Ask(owner, warning, T("Remote desktop"), true)) return;
        await maintenance.AcceptRemoteDesktopAsync(isAccepted);
    }

    private async Task RestartAsync(string question, Func<Task> restart)
    {
        if (Confirmation.Ask(owner, T($"{question}\n\nWhat was not saved in the open apps may be lost."), T("Restart"), true)) await restart();
    }
}
