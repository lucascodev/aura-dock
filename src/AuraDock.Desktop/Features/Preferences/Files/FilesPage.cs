using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Desktop.Features.ThemeEditing;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Files;

internal sealed class FilesPage(PageContext page) : IPreferencePage
{
    public PreferencePage Create() => new("Arquivos", "\uE8B7", "#3FA2F7", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        page.CreateSwitch("Mostrar extensões dos arquivos", WindowsSwitch.ShowFileExtensions, "Vale para o Explorador e janelas de abrir e salvar."),
        page.CreateSwitch("Mostrar arquivos ocultos", WindowsSwitch.ShowHiddenFiles, "Vale para o Explorador. No Aura Dock, use Ctrl+H em Arquivos."),
        page.CreateSwitch("Perguntar o que fazer ao conectar um dispositivo", WindowsSwitch.AutoPlay),
        page.Link("Apps padrão por tipo de arquivo", "defaultapps"),
        page.Link("Backup do Windows e OneDrive", "backup"),
        ActionRow.Open("Aparência do gerenciador de arquivos", () => page.Navigation.ShowAuraDockSettings(SettingsPage.Theme))
    ];
}
