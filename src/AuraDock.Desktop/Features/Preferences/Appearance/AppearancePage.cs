using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Desktop.Features.ThemeEditing;
using AuraDock.UseCases.Computer.Appearance;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Appearance;

internal sealed class AppearancePage(IAccentColor accentColor, PageContext page) : IPreferencePage
{
    private readonly AccentRows accent = new(accentColor, page.Theme, page.Owner);

    public PreferencePage Create() => new(T("Appearance"), "\uE771", "#BF5AF2", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        page.CreateSwitch(T("Apps in dark mode"), WindowsSwitch.DarkApps),
        page.CreateSwitch(T("Windows in dark mode"), WindowsSwitch.DarkSystem, T("Menus and panels of Windows itself.")),
        page.CreateSwitch(T("Transparency"), WindowsSwitch.Transparency),
        accent.Create(),
        new HeadingRow(T("More options")),
        page.Link(T("Windows themes"), "themes"),
        ActionRow.Open(T("Dock, menus and windows of Aura Dock"), () => page.Navigation.ShowAuraDockSettings(SettingsPage.Theme))
    ];
}
