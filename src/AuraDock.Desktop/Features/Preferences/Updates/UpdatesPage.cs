using AuraDock.Desktop.Features.Preferences.Rows;

namespace AuraDock.Desktop.Features.Preferences.Updates;

internal sealed class UpdatesPage(UpdateServices services, PageContext page) : IPreferencePage
{
    private readonly PauseRows pause = new(services.Pause);
    private readonly UpdateRows updates = new(services.Updates, page.OpenWindows);

    public PreferencePage Create() => new("Atualizações", "\uE895", "#30B0C7", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new InformationRow("Versão instalada", services.Machine.Read().WindowsVersion),
        pause.Create(),
        ..updates.Create(),
        new HeadingRow("Mais opções"),
        page.Link("Horário ativo e reinício", "windowsupdate"),
        page.Link("Atualizações opcionais e drivers", "windowsupdate-optionalupdates"),
        ActionRow.Open("Microsoft Store", page.System.OpenStore)
    ];
}
