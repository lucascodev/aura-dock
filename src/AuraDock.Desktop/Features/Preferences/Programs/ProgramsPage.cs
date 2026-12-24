using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Programs;

namespace AuraDock.Desktop.Features.Preferences.Programs;

internal sealed class ProgramsPage(IInstalledPrograms programs, PageContext page) : IPreferencePage
{
    public PreferencePage Create() => new("Apps instalados", "\uECAA", "#5E5CE6", CreateRows) { CreateView = () => new ProgramsView(programs, page.Owner), ScrollsItself = true };

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        page.Link("Apps padrão", "defaultapps"),
        page.Link("Recursos opcionais do Windows", "optionalfeatures")
    ];
}
