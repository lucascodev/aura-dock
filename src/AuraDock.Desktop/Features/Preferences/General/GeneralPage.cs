using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.General;

internal sealed class GeneralPage(GeneralServices services, PageContext page) : IPreferencePage
{
    private readonly MaintenanceRows maintenance = new(services.Maintenance, page.OpenWindows, page.Theme, page.Owner);

    public PreferencePage Create() => new(T("General"), "\uE713", "#8E8E93", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows()
    {
        var machine = services.Machine.Read();
        return
        [
            maintenance.CreateIdentity(),
            new HeadingRow(T("This PC")),
            new InformationRow(T("System"), T($"{machine.WindowsName}, version {machine.WindowsVersion}")),
            new InformationRow(T("Processor"), machine.Processor),
            new InformationRow(T("Memory"), FileSizeFormatter.Format(machine.MemoryBytes)),
            new InformationRow(T("Up for"), FormatUptime(machine.Uptime)),
            ActionRow.Open(T("PC details"), page.Navigation.ShowAbout),
            ActionRow.Open(T("Task Manager"), page.Navigation.ShowTaskManager),
            new HeadingRow(T("Clipboard and access")),
            page.CreateSwitch(T("Clipboard history"), WindowsSwitch.ClipboardHistory, T("Win+V shows the last copied items.")),
            maintenance.CreateClipboard(),
            maintenance.CreateRemoteDesktop(),
            ..maintenance.CreateRecovery()
        ];
    }

    private static string FormatUptime(TimeSpan uptime) => uptime.TotalDays >= 1
        ? $"{(int)uptime.TotalDays} d {uptime.Hours} h"
        : $"{uptime.Hours} h {uptime.Minutes} min";
}
