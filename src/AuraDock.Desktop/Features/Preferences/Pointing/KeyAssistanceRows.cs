using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Accessibility;

namespace AuraDock.Desktop.Features.Preferences.Pointing;

internal sealed class KeyAssistanceRows(IAccessibilityOptions options)
{
    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow(T("Typing help")),
        SwitchRow.Create(T("Sticky keys"), () => options.StickyKeys, value => options.StickyKeys = value, T("Press Ctrl, Shift or Alt once, without holding.")),
        SwitchRow.Create(T("Turn on sticky keys by pressing Shift 5 times"), () => options.StickyKeysShortcut, value => options.StickyKeysShortcut = value, T("Turn off so that it does not get in the way in games.")),
        SwitchRow.Create(T("Filter keys"), () => options.FilterKeys, value => options.FilterKeys = value, T("Ignores quick or repeated presses.")),
        SwitchRow.Create(T("Turn on filter keys by holding Shift for 8 seconds"), () => options.FilterKeysShortcut, value => options.FilterKeysShortcut = value),
        SwitchRow.Create(T("Sound when Caps Lock and Num Lock are pressed"), () => options.ToggleKeysSound, value => options.ToggleKeysSound = value)
    ];
}
