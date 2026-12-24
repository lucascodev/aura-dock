using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Protection;

namespace AuraDock.Desktop.Features.Preferences.Privacy;

internal sealed class ProtectionRows(ISystemProtection protection, Action<string> openWindowsPage)
{
    private static readonly (string Text, ProtectionArea Area)[] Areas =
    [
        ("Antivírus", ProtectionArea.Antivirus),
        ("Firewall", ProtectionArea.Firewall),
        ("Atualizações automáticas", ProtectionArea.Updates),
        ("Aviso ao abrir como administrador", ProtectionArea.AccountControl)
    ];

    private string lastScan = "";

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow("Proteção"),
        new LiveRows("Antivírus, firewall e verificação rápida", ReadAsync)
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var states = await Task.Run(() => Areas.Select(area => (area.Text, Health: protection.GetHealth(area.Area))).ToList());
        var rows = states.Select(state => (PreferenceRow)new InformationRow(state.Text, Describe(state.Health))).ToList();
        rows.Add(new ActionRow("Verificação rápida", "Verificar", () => ScanAsync(refresh), lastScan.Length > 0 ? lastScan : "Usa o Microsoft Defender e leva alguns minutos."));
        rows.Add(new ActionRow("Segurança do Windows", "Windows ↗", () =>
        {
            openWindowsPage("windowsdefender");
            return Task.CompletedTask;
        }, "Para ligar ou desligar proteções e ver ameaças."));
        return rows;
    }

    private async Task ScanAsync(Action refresh)
    {
        var result = await protection.ScanAsync();
        lastScan = result == QuickScanResult.Clean
            ? $"Terminou às {RegionalDisplay.Current.FormatTime(DateTime.Now)}: nada encontrado."
            : $"Terminou às {RegionalDisplay.Current.FormatTime(DateTime.Now)} com um aviso. Veja em Segurança do Windows.";
        refresh();
    }

    private static string Describe(ProtectionHealth health) => health switch
    {
        ProtectionHealth.Good => "Ligado e em dia",
        ProtectionHealth.Poor => "Precisa de atenção",
        ProtectionHealth.Paused => "Pausado",
        ProtectionHealth.NotMonitored => "O Windows não acompanha",
        _ => "Não foi possível ler"
    };
}
