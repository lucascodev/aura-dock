using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Desktop.Features.ThemeEditing;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Files;

internal sealed class FilesPage(PageContext page) : IPreferencePage
{
    public PreferencePage Create() => new(T("Files"), "\uE8B7", "#3FA2F7", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        page.CreateSwitch(T("Show file extensions"), WindowsSwitch.ShowFileExtensions, T("Applies to Explorer and to the open and save windows.")),
        page.CreateSwitch(T("Show hidden files"), WindowsSwitch.ShowHiddenFiles, T("Applies to Explorer. In Aura Dock, use Ctrl+H in Files.")),
        page.CreateSwitch(T("Ask what to do when a device is connected"), WindowsSwitch.AutoPlay),
        page.Link(T("Default apps by file type"), "defaultapps"),
        page.Link(T("Windows Backup and OneDrive"), "backup"),
        ActionRow.Open(T("Appearance of the file manager"), () => page.Navigation.ShowAuraDockSettings(SettingsPage.Theme))
    ];
}
