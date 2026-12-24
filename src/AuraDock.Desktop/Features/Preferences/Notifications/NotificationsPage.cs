using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Switches;
using AuraDock.UseCases.Notifications.Quiet;
using AuraDock.UseCases.Notifications;

namespace AuraDock.Desktop.Features.Preferences.Notifications;

internal sealed class NotificationsPage(INotifyingApps apps, DoNotDisturb doNotDisturb, PageContext page) : IPreferencePage
{
    private readonly QuietRows quiet = new(doNotDisturb, page.OpenWindows);

    public PreferencePage Create() => new(T("Notifications"), "\uEA8F", "#FF453A", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        ..quiet.Create(),
        page.CreateSwitch(T("Windows notices on the screen"), WindowsSwitch.NotificationBanners, T("Turn off to see the notifications only in the panel of Aura Dock. It may take effect after signing out and in again.")),
        page.Link(T("Allow Aura Dock to read the notifications"), "privacy-notifications"),
        new HeadingRow(T("Notifications of each app")),
        new LiveRows(T("Notifications of each app"), ReadNotifyingAppsAsync, "", T("Reading apps…"))
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadNotifyingAppsAsync(Action refresh)
    {
        var known = await Task.Run(apps.GetAll);
        return known.Count == 0
            ? [new InformationRow(T("No app has sent notifications yet"), "")]
            : known.Select(app => (PreferenceRow)SwitchRow.Create(app.Name, () => apps.IsEnabled(app.Id), value => apps.SetEnabled(app.Id, value))).ToList();
    }
}
