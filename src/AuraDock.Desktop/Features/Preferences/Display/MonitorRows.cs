using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Display;

namespace AuraDock.Desktop.Features.Preferences.Display;

// Scale, HDR and, with two monitors or more, which one is the main and where each one is.
internal sealed class MonitorRows(IMonitors source, ShellTheme theme)
{
    private static readonly (string Text, MonitorSide Side)[] Sides =
        [("À esquerda", MonitorSide.Left), ("À direita", MonitorSide.Right), ("Acima", MonitorSide.Above), ("Abaixo", MonitorSide.Below)];

    public async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var monitors = await Task.Run(source.GetAll);
        var rows = monitors.Where(monitor => monitor.UsesHdr is not null).Select(monitor => (PreferenceRow)SwitchRow.Create(
            monitors.Count == 1 ? "HDR" : $"HDR em {monitor.Name}",
            () => source.GetAll().FirstOrDefault(current => current.Device == monitor.Device)?.UsesHdr == true,
            value => source.SetHdr(monitor.Device, value),
            "Mais brilho e cores em vídeos e jogos compatíveis.")).ToList();
        rows.InsertRange(0, monitors.Select(monitor => new ChoiceRow(monitors.Count == 1 ? "Escala da tela" : $"Escala em {monitor.Name}", () => CreateScales(monitor.Device), "Tamanho de textos, janelas e ícones. Sem confirmar em 15 segundos, volta à anterior.")));
        if (monitors.Count < 2) return rows;

        rows.Add(new ChoiceRow("Monitor principal", () => monitors.Select(monitor => new ChoiceItem(monitor.Name, monitor.IsPrimary, () => ArrangeAsync(MonitorArrangement.MakePrimary(monitors, monitor.Device), refresh))).ToList(), "O Aura Dock aparece nele."));
        var primary = monitors.First(monitor => monitor.IsPrimary);
        rows.AddRange(monitors.Where(monitor => !monitor.IsPrimary).Select(monitor => new ChoiceRow($"Posição de {monitor.Name}", () => Sides.Select(option => new ChoiceItem(
            option.Text,
            MonitorArrangement.FindSide(monitor.Bounds, primary.Bounds) == option.Side,
            () => ArrangeAsync(MonitorArrangement.Move(monitors, monitor.Device, option.Side), refresh))).ToList(), $"Em relação a {primary.Name}.")));
        return rows;
    }

    private List<ChoiceItem> CreateScales(string device) => source.GetScale(device) is not { } scale ? [] : scale.Options
        .Select(percent => new ChoiceItem(percent == scale.Recommended ? $"{percent}% (recomendada)" : $"{percent}%", percent == scale.CurrentPercent, () => ChangeScaleAsync(device, scale.CurrentPercent, percent)))
        .ToList();

    private async Task ChangeScaleAsync(string device, int current, int wanted)
    {
        if (wanted == current) return;
        await Task.Run(() => source.SetScale(device, wanted));
        if (new DisplayConfirmationWindow(theme).ShowDialog() != true) await Task.Run(() => source.SetScale(device, current));
    }

    private async Task ArrangeAsync(IReadOnlyList<DisplayMonitor> monitors, Action refresh)
    {
        await Task.Run(() => source.Arrange(monitors));
        refresh();
    }
}
