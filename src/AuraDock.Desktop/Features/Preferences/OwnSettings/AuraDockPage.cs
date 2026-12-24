using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Desktop.Features.ThemeEditing;

namespace AuraDock.Desktop.Features.Preferences.OwnSettings;

internal sealed class AuraDockPage(OwnServices services, PageContext page) : IPreferencePage
{
    public const string Title = "Aura Dock";

    private readonly AppUpdateRows updates = new(services.Updates, page);

    public PreferencePage Create() => new(Title, "\uE90E", "#2563EB", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new ViewRow(T("About Aura Dock"), () => new AboutView(services.Machine, () => page.Navigation.OpenFolder(services.Folder)), T("Version, settings folder and error log")),
        ..updates.Create(),
        new HeadingRow(T("Preferences")),
        new LanguageRow(services.Language, page).Create(),
        ActionRow.Open(T("Theme, dock and animations"), () => page.Navigation.ShowAuraDockSettings(SettingsPage.Theme)),
        ActionRow.Open(T("Apps of the dock"), () => page.Navigation.ShowAuraDockSettings(SettingsPage.Apps)),
        ActionRow.Open(T("Header of the apps"), () => page.Navigation.ShowAuraDockSettings(SettingsPage.Headers)),
        ActionRow.Open(T("Desktop and widgets"), () => page.Navigation.ShowAuraDockSettings(SettingsPage.Desktop)),
        SwitchRow.Create(T("Open with Windows"), () => services.Startup.StartsAuraDock, value => services.Startup.StartsAuraDock = value),
        new HeadingRow(T("Information")),
        new InformationRow(T("Created by"), "Lucas Reis"),
        new InformationRow(T("License"), T("MIT, free and open source")),
        new InformationRow(T("Privacy"), T("No telemetry. The internet is used only to look for a new version, if you ask")),
        new InformationRow(T("Trademarks"), T("Independent project, with no connection to Apple, Microsoft, GNOME or KDE"))
    ];
}
