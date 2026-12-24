using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Power;

namespace AuraDock.Desktop.Features.Preferences.Power;

internal sealed class PowerPage(IPowerTimeouts timeouts, IPowerPlans plans, PageContext page) : IPreferencePage
{
    private static readonly int[] TimeoutMinutes = [5, 10, 15, 30, 60, 120, 0];
    private static readonly (string Text, PowerMode Mode)[] PowerModes =
        [("Economia", PowerMode.Efficiency), ("Equilibrado", PowerMode.Balanced), ("Desempenho", PowerMode.Performance)];

    public PreferencePage Create() => new("Energia", "\uE945", "#FF9F0A", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new ChoiceRow("Desligar a tela depois de", () => CreateTimeouts(PowerTimeout.Screen), "Com o PC ligado na tomada."),
        new ChoiceRow("Suspender o PC depois de", () => CreateTimeouts(PowerTimeout.Sleep), "Com o PC ligado na tomada."),
        new ChoiceRow("Modo de energia", CreatePowerModes, "Mais desempenho gasta mais energia e esquenta mais."),
        new ChoiceRow("Plano de energia", CreatePowerPlans),
        new ActionRow("Suspender agora", "Suspender", () => RowActions.Run(page.System.Suspend)),
        new ActionRow("Bloquear a tela", "Bloquear", () => RowActions.Run(page.System.Lock))
    ];

    // Without support for the choice the list is empty, and the row is hidden.
    private List<ChoiceItem> CreatePowerModes() => plans.GetMode() is not { } current ? [] : PowerModes
        .Select(option => new ChoiceItem(option.Text, option.Mode == current, () => Task.Run(() => plans.SetMode(option.Mode))))
        .ToList();

    private List<ChoiceItem> CreatePowerPlans()
    {
        var available = plans.GetPlans();
        return available.Count < 2 ? [] : available.Select(plan => new ChoiceItem(plan.Name, plan.IsActive, () => Task.Run(() => plans.SetPlan(plan)))).ToList();
    }

    private List<ChoiceItem> CreateTimeouts(PowerTimeout timeout)
    {
        var current = timeouts.GetMinutes(timeout);
        // Zero means never, which reads better at the end.
        var options = TimeoutMinutes.Append(current).Distinct().OrderBy(minutes => minutes == 0 ? int.MaxValue : minutes);
        return options.Select(minutes => new ChoiceItem(FormatMinutes(minutes), minutes == current, () => RowActions.Run(() => timeouts.SetMinutes(timeout, minutes)))).ToList();
    }

    private static string FormatMinutes(int minutes) => minutes switch
    {
        0 => "Nunca",
        < 60 => $"{minutes} min",
        _ when minutes % 60 == 0 => $"{minutes / 60} h",
        _ => $"{minutes / 60} h {minutes % 60} min"
    };
}
