using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.General;

internal sealed class GeneralPage(GeneralServices services, PageContext page) : IPreferencePage
{
    private readonly MaintenanceRows maintenance = new(services.Maintenance, page.OpenWindows, page.Theme, page.Owner);

    public PreferencePage Create() => new("Geral", "\uE713", "#8E8E93", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows()
    {
        var machine = services.Machine.Read();
        return
        [
            maintenance.CreateIdentity(),
            new HeadingRow("Este PC"),
            new InformationRow("Sistema", $"{machine.WindowsName}, versão {machine.WindowsVersion}"),
            new InformationRow("Processador", machine.Processor),
            new InformationRow("Memória", FileSizeFormatter.Format(machine.MemoryBytes)),
            new InformationRow("Ligado há", FormatUptime(machine.Uptime)),
            ActionRow.Open("Detalhes do PC", page.Navigation.ShowAbout),
            ActionRow.Open("Gerenciador de Tarefas", page.Navigation.ShowTaskManager),
            new HeadingRow("Área de transferência e acesso"),
            page.CreateSwitch("Histórico da área de transferência", WindowsSwitch.ClipboardHistory, "Win+V mostra os últimos itens copiados."),
            maintenance.CreateClipboard(),
            maintenance.CreateRemoteDesktop(),
            ..maintenance.CreateRecovery()
        ];
    }

    private static string FormatUptime(TimeSpan uptime) => uptime.TotalDays >= 1
        ? $"{(int)uptime.TotalDays} d {uptime.Hours} h"
        : $"{uptime.Hours} h {uptime.Minutes} min";
}
