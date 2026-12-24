using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Machine;

namespace AuraDock.Desktop.Features.Preferences.General;

internal sealed class MaintenanceRows(ISystemMaintenance maintenance, Action<string> openWindowsPage, ShellTheme theme, Window owner)
{
    private string lastPoint = "";

    public PreferenceRow CreateIdentity() => new LiveRows("Nome do computador e ativação", ReadIdentityAsync);

    public PreferenceRow CreateRemoteDesktop() => new SwitchRow(
        "Área de trabalho remota",
        () => Task.Run(maintenance.AcceptsRemoteDesktop),
        AcceptRemoteDesktopAsync,
        "Permite controlar este PC a partir de outro. Exige administrador.");

    public PreferenceRow CreateClipboard() => new ActionRow("Limpar o histórico da área de transferência", "Limpar", () =>
    {
        if (!maintenance.ClearClipboardHistory()) throw new InvalidOperationException("O histórico não pôde ser limpo. Confira se ele está ligado.");
        return Task.CompletedTask;
    }, "Os itens fixados ficam.");

    public IReadOnlyList<PreferenceRow> CreateRecovery() =>
    [
        new HeadingRow("Recuperação"),
        new LiveRows("Criar ponto de restauração", ReadRestoreAsync),
        new ActionRow("Reiniciar nas opções avançadas", "Reiniciar", () => RestartAsync("Reiniciar agora nas opções avançadas?", maintenance.RestartToRecoveryAsync), "Modo de segurança, reparo e linha de comando. Exige administrador."),
        new ActionRow("Reiniciar na BIOS", "Reiniciar", () => RestartAsync("Reiniciar agora e abrir a BIOS?", maintenance.RestartToFirmwareAsync), "Exige administrador."),
        new ActionRow("Restaurar o PC ao estado de fábrica", "Windows ↗", () =>
        {
            openWindowsPage("recovery");
            return Task.CompletedTask;
        })
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadIdentityAsync(Action refresh)
    {
        var (name, isActivated) = await Task.Run(() => (maintenance.GetName(), maintenance.IsActivated()));
        return
        [
            new ActionRow(name.Current, "Renomear", () => RenameAsync(name, refresh), name.WaitsForRestart ? $"Vira {name.Pending} quando o PC reiniciar." : "Nome do computador na rede."),
            new ActionRow("Ativação do Windows", "Windows ↗", () =>
            {
                openWindowsPage("activation");
                return Task.CompletedTask;
            }, isActivated switch
            {
                true => "Ativado",
                false => "Não ativado",
                _ => "Não foi possível ler"
            })
        ];
    }

    private async Task<IReadOnlyList<PreferenceRow>> ReadRestoreAsync(Action refresh)
    {
        await Task.CompletedTask;
        return
        [
            new ActionRow("Criar ponto de restauração", "Criar", async () =>
            {
                await maintenance.CreateRestorePointAsync();
                lastPoint = "Pedido aceito. Veja o ponto em Voltar a um ponto anterior.";
                refresh();
            }, lastPoint.Length > 0 ? lastPoint : "O Windows guarda no máximo um por dia feito assim. Exige administrador."),
            ActionRow.Open("Voltar a um ponto anterior", maintenance.OpenRestorePoints, "Abre a Restauração do Sistema.")
        ];
    }

    private async Task RenameAsync(ComputerName name, Action refresh)
    {
        var prompt = new TextPromptWindow("Renomear o PC", name.WaitsForRestart ? name.Pending : name.Current, theme, "Até 15 letras, números ou hífen") { Owner = owner };
        if (prompt.ShowDialog() != true || prompt.Value == name.Current) return;
        await maintenance.RenameAsync(prompt.Value);
        refresh();
    }

    private async Task AcceptRemoteDesktopAsync(bool isAccepted)
    {
        const string warning = "Ligar a área de trabalho remota?\n\nQuem tiver o usuário e a senha de um administrador poderá controlar este PC pela rede. Use uma senha forte.";
        if (isAccepted && !Confirmation.Ask(owner, warning, "Área de trabalho remota", true)) return;
        await maintenance.AcceptRemoteDesktopAsync(isAccepted);
    }

    private async Task RestartAsync(string question, Func<Task> restart)
    {
        if (Confirmation.Ask(owner, $"{question}\n\nO que não foi salvo nos apps abertos pode se perder.", "Reiniciar", true)) await restart();
    }
}
