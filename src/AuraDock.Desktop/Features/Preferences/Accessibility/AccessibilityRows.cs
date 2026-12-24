using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Accessibility;
using AuraDock.UseCases.Computer.ScreenColors;

namespace AuraDock.Desktop.Features.Preferences.Accessibility;

internal sealed class AccessibilityRows(IAccessibilityOptions options, ScreenColorControl colors)
{
    private static readonly int[] NotificationTimes = [5, 7, 15, 30, 60, 300];
    private static readonly (string Text, ColorFilter Filter)[] Filters =
    [
        ("Nenhum", ColorFilter.None),
        ("Tons de cinza", ColorFilter.Grayscale),
        ("Invertido", ColorFilter.Inverted),
        ("Cinza invertido", ColorFilter.GrayscaleInverted),
        ("Verde fraco (deuteranopia)", ColorFilter.WeakGreen),
        ("Vermelho fraco (protanopia)", ColorFilter.WeakRed),
        ("Azul fraco (tritanopia)", ColorFilter.WeakBlue)
    ];

    public IReadOnlyList<PreferenceRow> CreateVision() =>
    [
        new HeadingRow("Visão"),
        SwitchRow.Create("Animações do Windows", () => options.Animations, value => options.Animations = value, "Desligue se o movimento incomoda. As do Aura Dock ficam na página Aura Dock."),
        new ChoiceRow("Filtro de cor da tela", () => Filters.Select(option => new ChoiceItem(option.Text, option.Filter == colors.Settings.Filter, () => EditAsync(settings => settings with { Filter = option.Filter }))).ToList(), "Feito pelo Aura Dock, some quando ele fecha."),
        new SliderRow("Largura do cursor de texto", 1, 20, " px", () => options.CaretWidth, value => options.CaretWidth = (int)value),
        new ChoiceRow("Tempo das notificações na tela", () => NotificationTimes.Append(options.NotificationSeconds).Distinct().Order().Select(seconds => new ChoiceItem(
            seconds < 60 ? $"{seconds} s" : $"{seconds / 60} min",
            seconds == options.NotificationSeconds,
            () => Task.Run(() => options.NotificationSeconds = seconds))).ToList())
    ];

    public IReadOnlyList<PreferenceRow> CreateTools() =>
    [
        new HeadingRow("Ferramentas"),
        ActionRow.Open("Lupa", () => options.Open(AccessibilityTool.Magnifier), "Win+Esc fecha."),
        ActionRow.Open("Narrador", () => options.Open(AccessibilityTool.Narrator), "Lê a tela em voz alta. Win+Ctrl+Enter fecha."),
        ActionRow.Open("Teclado na tela", () => options.Open(AccessibilityTool.ScreenKeyboard))
    ];

    private Task EditAsync(Func<ScreenColorSettings, ScreenColorSettings> change) => Task.Run(() => colors.Edit(change));
}
