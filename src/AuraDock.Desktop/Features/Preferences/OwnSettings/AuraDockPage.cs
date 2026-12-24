using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Desktop.Features.ThemeEditing;

namespace AuraDock.Desktop.Features.Preferences.OwnSettings;

internal sealed class AuraDockPage(OwnServices services, PageContext page) : IPreferencePage
{
    public PreferencePage Create() => new("Aura Dock", "\uE90E", "#2563EB", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new ViewRow("Sobre o Aura Dock", () => new AboutView(services.Machine, () => page.Navigation.OpenFolder(services.Folder)), "Versão, pasta de configurações e registro de erros"),
        new HeadingRow("Ajustes"),
        ActionRow.Open("Tema, dock e animações", () => page.Navigation.ShowAuraDockSettings(SettingsPage.Theme)),
        ActionRow.Open("Apps do dock", () => page.Navigation.ShowAuraDockSettings(SettingsPage.Apps)),
        ActionRow.Open("Header dos apps", () => page.Navigation.ShowAuraDockSettings(SettingsPage.Headers)),
        ActionRow.Open("Área de trabalho e widgets", () => page.Navigation.ShowAuraDockSettings(SettingsPage.Desktop)),
        SwitchRow.Create("Abrir com o Windows", () => services.Startup.StartsAuraDock, value => services.Startup.StartsAuraDock = value),
        new HeadingRow("Informações"),
        new InformationRow("Criado por", "Lucas Reis"),
        new InformationRow("Licença", "MIT, gratuito e de código aberto"),
        new InformationRow("Privacidade", "Sem telemetria. Nada é enviado pela internet"),
        new InformationRow("Marcas", "Projeto independente, sem ligação com Apple, Microsoft ou GNOME")
    ];
}
