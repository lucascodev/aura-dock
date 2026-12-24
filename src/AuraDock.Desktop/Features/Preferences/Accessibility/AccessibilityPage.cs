using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Accessibility;
using AuraDock.UseCases.Computer.ScreenColors;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Accessibility;

internal sealed class AccessibilityPage(IAccessibilityOptions options, ScreenColorControl colors, PageContext page) : IPreferencePage
{
    private readonly AccessibilityRows accessibility = new(options, colors);

    public PreferencePage Create() => new("Acessibilidade", "\uE776", "#0A84FF", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        ..accessibility.CreateVision(),
        page.CreateSwitch("Sempre mostrar as barras de rolagem", WindowsSwitch.AlwaysShowScrollBars),
        ..accessibility.CreateTools(),
        new HeadingRow("Mais opções"),
        page.Link("Tamanho do texto", "easeofaccess-display"),
        page.Link("Temas de contraste", "easeofaccess-highcontrast"),
        page.Link("Legendas", "easeofaccess-closedcaptioning"),
        page.Link("Áudio mono e alertas visuais", "easeofaccess-audio")
    ];
}
