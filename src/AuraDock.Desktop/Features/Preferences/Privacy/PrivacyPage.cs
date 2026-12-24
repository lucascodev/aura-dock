using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Privacy;
using AuraDock.UseCases.Computer.Protection;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Privacy;

internal sealed class PrivacyPage(IAppPermissions appPermissions, ISystemProtection systemProtection, PageContext page) : IPreferencePage
{
    private readonly ProtectionRows protection = new(systemProtection, page.OpenWindows);
    private readonly PermissionRows permissions = new(appPermissions, page.OpenWindows);

    public PreferencePage Create() => new("Privacidade e segurança", "\uE72E", "#0A84FF", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        ..protection.Create(),
        new HeadingRow("Privacidade"),
        page.CreateSwitch("ID de anúncios", WindowsSwitch.AdvertisingId, "Permite que apps mostrem anúncios com base no seu uso."),
        page.CreateSwitch("Dicas e anúncios com base no diagnóstico", WindowsSwitch.TailoredExperiences),
        page.CreateSwitch("Registrar os apps que você abre", WindowsSwitch.AppLaunchTracking, "Usado pelo Windows nas sugestões do Iniciar e da busca."),
        page.CreateSwitch("Sites podem ver sua lista de idiomas", WindowsSwitch.LanguageListForSites),
        ..permissions.Create(),
        new HeadingRow("Mais opções"),
        page.Link("Criptografia do dispositivo", "deviceencryption"),
        page.Link("Localizar meu dispositivo", "findmydevice"),
        page.Link("Histórico de atividades", "privacy-activityhistory"),
        page.Link("Diagnóstico enviado à Microsoft", "privacy-feedback"),
        page.Link("Pesquisa do Windows", "search-permissions")
    ];
}
