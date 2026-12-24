using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Protection;

namespace AuraDock.Desktop.Features.Preferences.Privacy;

internal sealed class ProtectionRows(ISystemProtection protection, Action<string> openWindowsPage)
{
    private static readonly (string Text, ProtectionArea Area)[] Areas =
    [
        (T("Antivirus"), ProtectionArea.Antivirus),
        ("Firewall", ProtectionArea.Firewall),
        (T("Automatic updates"), ProtectionArea.Updates),
        (T("Warning when opening as administrator"), ProtectionArea.AccountControl)
    ];

    private string lastScan = "";

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow(T("Protection")),
        new LiveRows(T("Antivirus, firewall and quick scan"), ReadAsync)
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var states = await Task.Run(() => Areas.Select(area => (area.Text, Health: protection.GetHealth(area.Area))).ToList());
        var rows = states.Select(state => (PreferenceRow)new InformationRow(state.Text, Describe(state.Health))).ToList();
        rows.Add(new ActionRow(T("Quick scan"), T("Scan"), () => ScanAsync(refresh), lastScan.Length > 0 ? lastScan : T("Uses Microsoft Defender and takes a few minutes.")));
        rows.Add(new ActionRow(T("Windows Security"), "Windows ↗", () =>
        {
            openWindowsPage("windowsdefender");
            return Task.CompletedTask;
        }, T("To turn protections on or off and see threats.")));
        return rows;
    }

    private async Task ScanAsync(Action refresh)
    {
        var result = await protection.ScanAsync();
        lastScan = result == QuickScanResult.Clean
            ? T($"Finished at {RegionalDisplay.Current.FormatTime(DateTime.Now)}: nothing found.")
            : T($"Finished at {RegionalDisplay.Current.FormatTime(DateTime.Now)} with a warning. See it in Windows Security.");
        refresh();
    }

    private static string Describe(ProtectionHealth health) => health switch
    {
        ProtectionHealth.Good => T("On and up to date"),
        ProtectionHealth.Poor => T("Needs attention"),
        ProtectionHealth.Paused => T("Paused"),
        ProtectionHealth.NotMonitored => T("Not tracked by Windows"),
        _ => T("Could not be read")
    };
}
