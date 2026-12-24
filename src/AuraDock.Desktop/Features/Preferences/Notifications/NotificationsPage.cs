using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Switches;
using AuraDock.UseCases.Notifications.Quiet;
using AuraDock.UseCases.Notifications;

namespace AuraDock.Desktop.Features.Preferences.Notifications;

internal sealed class NotificationsPage(INotifyingApps apps, DoNotDisturb doNotDisturb, PageContext page) : IPreferencePage
{
    private readonly QuietRows quiet = new(doNotDisturb, page.OpenWindows);

    public PreferencePage Create() => new("Notificações", "\uEA8F", "#FF453A", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        ..quiet.Create(),
        page.CreateSwitch("Avisos do Windows na tela", WindowsSwitch.NotificationBanners, "Desligue para ver as notificações só no painel do Aura Dock. Pode valer depois de sair e entrar na conta."),
        page.Link("Permitir que o Aura Dock leia as notificações", "privacy-notifications"),
        new HeadingRow("Notificações de cada app"),
        new LiveRows("Notificações de cada app", ReadNotifyingAppsAsync, "", "Lendo apps…")
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadNotifyingAppsAsync(Action refresh)
    {
        var known = await Task.Run(apps.GetAll);
        return known.Count == 0
            ? [new InformationRow("Nenhum app enviou notificações ainda", "")]
            : known.Select(app => (PreferenceRow)SwitchRow.Create(app.Name, () => apps.IsEnabled(app.Id), value => apps.SetEnabled(app.Id, value))).ToList();
    }
}
