using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Accounts;

internal sealed class AccountsPage(AccountServices services, PageContext page) : IPreferencePage
{
    public const string Title = "Contas";
    private readonly AccountRows accounts = new(services, page.Theme, page.Owner);

    public PreferencePage Create() => new(Title, "\uE77B", "#8E8E93", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        accounts.CreateProfile(),
        new HeadingRow("Entrada e bloqueio"),
        accounts.CreateSecurity(),
        page.CreateSwitch("Bloquear quando o celular se afastar", WindowsSwitch.DynamicLock, "O celular precisa estar pareado por Bluetooth."),
        page.CreateSwitch("Reabrir os apps depois de reiniciar", WindowsSwitch.ReopenApps, "Só os que aceitam ser reabertos pelo Windows."),
        new ActionRow("Bloquear a tela", "Bloquear", () => RowActions.Run(page.System.Lock)),
        new ActionRow("Sair da conta", "Sair", () => RowActions.Run(SignOut), "Fecha todos os apps."),
        ..accounts.CreateLists(),
        new HeadingRow("Mais opções"),
        page.Link("Senha, PIN e biometria", "signinoptions", "Mudar senha e PIN continua no Windows, por segurança."),
        page.Link("Foto na tela de entrada", "yourinfo", "A foto escolhida aqui vale para o Aura Dock."),
        page.Link("E-mail e contas de apps", "emailandaccounts"),
        page.Link("Família e contas Microsoft", "otherusers"),
        page.Link("Sincronização", "sync"),
        page.Link("Conectar conta de trabalho ou escola", "workplace")
    ];

    private void SignOut()
    {
        if (Confirmation.Ask(page.Owner, "Sair da conta agora? O que não foi salvo nos apps abertos pode se perder.", "Sair da conta", true)) page.System.SignOut();
    }
}
