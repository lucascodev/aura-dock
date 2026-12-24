using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Accessibility;
using AuraDock.UseCases.Computer.ScreenColors;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Accessibility;

internal sealed class AccessibilityPage(IAccessibilityOptions options, ScreenColorControl colors, PageContext page) : IPreferencePage
{
    private readonly AccessibilityRows accessibility = new(options, colors);

    public PreferencePage Create() => new(T("Accessibility"), "\uE776", "#0A84FF", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        ..accessibility.CreateVision(),
        page.CreateSwitch(T("Always show the scroll bars"), WindowsSwitch.AlwaysShowScrollBars),
        ..accessibility.CreateTools(),
        new HeadingRow(T("More options")),
        page.Link(T("Text size"), "easeofaccess-display"),
        page.Link(T("Contrast themes"), "easeofaccess-highcontrast"),
        page.Link(T("Captions"), "easeofaccess-closedcaptioning"),
        page.Link(T("Mono audio and visual alerts"), "easeofaccess-audio")
    ];
}
