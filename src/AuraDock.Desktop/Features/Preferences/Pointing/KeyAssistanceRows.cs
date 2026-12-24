using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Accessibility;

namespace AuraDock.Desktop.Features.Preferences.Pointing;

internal sealed class KeyAssistanceRows(IAccessibilityOptions options)
{
    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow("Ajuda para digitar"),
        SwitchRow.Create("Teclas de aderência", () => options.StickyKeys, value => options.StickyKeys = value, "Aperte Ctrl, Shift ou Alt uma vez, sem segurar."),
        SwitchRow.Create("Ligar as de aderência com Shift 5 vezes", () => options.StickyKeysShortcut, value => options.StickyKeysShortcut = value, "Desligue para não atrapalhar em jogos."),
        SwitchRow.Create("Teclas de filtro", () => options.FilterKeys, value => options.FilterKeys = value, "Ignora toques rápidos ou repetidos."),
        SwitchRow.Create("Ligar as de filtro segurando Shift por 8 segundos", () => options.FilterKeysShortcut, value => options.FilterKeysShortcut = value),
        SwitchRow.Create("Som ao apertar Caps Lock e Num Lock", () => options.ToggleKeysSound, value => options.ToggleKeysSound = value)
    ];
}
