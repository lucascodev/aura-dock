using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Notifications.Quiet;

namespace AuraDock.Desktop.Features.Preferences.Notifications;

internal sealed class QuietRows(DoNotDisturb quiet, Action<string> openWindowsPage)
{
    private const int MorningHour = 8;

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow("Não perturbe"),
        new LiveRows("Não perturbe", ReadAsync),
        SwitchRow.Create("Ligar em um horário", () => quiet.Settings.HasSchedule, value => quiet.EditSchedule(settings => settings with { HasSchedule = value }), "Se você mudar na mão durante o horário, vale o que escolheu até o próximo."),
        new SliderRow("Não perturbe começa às", 0, 23, " h", () => quiet.Settings.StartHour, value => quiet.EditSchedule(settings => settings with { StartHour = (int)value })),
        new SliderRow("Não perturbe termina às", 0, 23, " h", () => quiet.Settings.EndHour, value => quiet.EditSchedule(settings => settings with { EndHour = (int)value })),
        new HeadingRow("Avisos")
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        await Task.Run(quiet.Update);
        if (!quiet.IsAvailable)
        {
            return [new ActionRow("Não perturbe", "Windows ↗", () =>
            {
                openWindowsPage("quiethours");
                return Task.CompletedTask;
            }, "Esta versão do Windows não respondeu ao Aura Dock.")];
        }
        var state = !quiet.IsOn ? "Os avisos aparecem na tela." : quiet.Settings.Until is { } end ? $"Ligado até {RegionalDisplay.Current.FormatMoment(end)}. As notificações vão só para o painel." : "Ligado. As notificações vão só para o painel.";
        return
        [
            new ChoiceRow("Não perturbe", () =>
            [
                CreateChoice("Desligado", !quiet.IsOn, quiet.TurnOff, refresh),
                CreateChoice("Ligado", quiet.IsOn && quiet.Settings.Until is null, () => quiet.TurnOn(), refresh),
                CreateChoice("Por 1 hora", false, () => quiet.TurnOn(DateTime.Now.AddHours(1)), refresh),
                CreateChoice("Por 4 horas", false, () => quiet.TurnOn(DateTime.Now.AddHours(4)), refresh),
                CreateChoice($"Até amanhã às {MorningHour} h", false, () => quiet.TurnOn(DateTime.Today.AddDays(1).AddHours(MorningHour)), refresh)
            ], state)
        ];
    }

    private static ChoiceItem CreateChoice(string text, bool isSelected, Action change, Action refresh) => new(text, isSelected, async () =>
    {
        await Task.Run(change);
        refresh();
    });
}
