using AuraDock.Desktop.Features.Preferences.Rows;

namespace AuraDock.Desktop.Features.Preferences.Updates;

internal sealed class UpdatesPage(UpdateServices services, PageContext page) : IPreferencePage
{
    private readonly PauseRows pause = new(services.Pause);
    private readonly UpdateRows updates = new(services.Updates, page.OpenWindows);

    public PreferencePage Create() => new(T("Updates"), "\uE895", "#30B0C7", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new InformationRow(T("Installed version"), services.Machine.Read().WindowsVersion),
        pause.Create(),
        ..updates.Create(),
        new HeadingRow(T("More options")),
        page.Link(T("Active hours and restart"), "windowsupdate"),
        page.Link(T("Optional updates and drivers"), "windowsupdate-optionalupdates"),
        ActionRow.Open("Microsoft Store", page.System.OpenStore)
    ];
}
