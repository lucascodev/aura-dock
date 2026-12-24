using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Desktop.Features.ThemeEditing;
using AuraDock.UseCases.Computer.Appearance;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Appearance;

internal sealed class AppearancePage(IAccentColor accentColor, PageContext page) : IPreferencePage
{
    private readonly AccentRows accent = new(accentColor, page.Theme, page.Owner);

    public PreferencePage Create() => new("Aparência", "\uE771", "#BF5AF2", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        page.CreateSwitch("Apps no modo escuro", WindowsSwitch.DarkApps),
        page.CreateSwitch("Windows no modo escuro", WindowsSwitch.DarkSystem, "Menus e painéis do próprio Windows."),
        page.CreateSwitch("Transparência", WindowsSwitch.Transparency),
        accent.Create(),
        new HeadingRow("Mais opções"),
        page.Link("Temas do Windows", "themes"),
        ActionRow.Open("Dock, menus e janelas do Aura Dock", () => page.Navigation.ShowAuraDockSettings(SettingsPage.Theme))
    ];
}
