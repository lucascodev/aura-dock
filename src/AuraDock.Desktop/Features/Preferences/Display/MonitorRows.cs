using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Display;

namespace AuraDock.Desktop.Features.Preferences.Display;

// Scale, HDR and, with two monitors or more, which one is the main and where each one is.
internal sealed class MonitorRows(IMonitors source, ShellTheme theme)
{
    private static readonly (string Text, MonitorSide Side)[] Sides =
        [(T("On the left"), MonitorSide.Left), (T("On the right"), MonitorSide.Right), (T("Above"), MonitorSide.Above), (T("Below"), MonitorSide.Below)];

    public async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var monitors = await Task.Run(source.GetAll);
        var rows = monitors.Where(monitor => monitor.UsesHdr is not null).Select(monitor => (PreferenceRow)SwitchRow.Create(
            monitors.Count == 1 ? "HDR" : T($"HDR on {monitor.Name}"),
            () => source.GetAll().FirstOrDefault(current => current.Device == monitor.Device)?.UsesHdr == true,
            value => source.SetHdr(monitor.Device, value),
            T("More brightness and color in compatible videos and games."))).ToList();
        rows.InsertRange(0, monitors.Select(monitor => new ChoiceRow(monitors.Count == 1 ? T("Display scale") : T($"Scale on {monitor.Name}"), () => CreateScales(monitor.Device), T("Size of texts, windows and icons. If not confirmed in 15 seconds, it goes back to the previous one."))));
        if (monitors.Count < 2) return rows;

        rows.Add(new ChoiceRow(T("Main monitor"), () => monitors.Select(monitor => new ChoiceItem(monitor.Name, monitor.IsPrimary, () => ArrangeAsync(MonitorArrangement.MakePrimary(monitors, monitor.Device), refresh))).ToList(), T("Aura Dock appears on it.")));
        var primary = monitors.First(monitor => monitor.IsPrimary);
        rows.AddRange(monitors.Where(monitor => !monitor.IsPrimary).Select(monitor => new ChoiceRow(T($"Position of {monitor.Name}"), () => Sides.Select(option => new ChoiceItem(
            option.Text,
            MonitorArrangement.FindSide(monitor.Bounds, primary.Bounds) == option.Side,
            () => ArrangeAsync(MonitorArrangement.Move(monitors, monitor.Device, option.Side), refresh))).ToList(), T($"Relative to {primary.Name}."))));
        return rows;
    }

    private List<ChoiceItem> CreateScales(string device) => source.GetScale(device) is not { } scale ? [] : scale.Options
        .Select(percent => new ChoiceItem(percent == scale.Recommended ? T($"{percent}% (recommended)") : $"{percent}%", percent == scale.CurrentPercent, () => ChangeScaleAsync(device, scale.CurrentPercent, percent)))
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
