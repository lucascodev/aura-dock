using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Accessibility;
using AuraDock.UseCases.Computer.ScreenColors;

namespace AuraDock.Desktop.Features.Preferences.Accessibility;

internal sealed class AccessibilityRows(IAccessibilityOptions options, ScreenColorControl colors)
{
    private static readonly int[] NotificationTimes = [5, 7, 15, 30, 60, 300];
    private static readonly (string Text, ColorFilter Filter)[] Filters =
    [
        (T("None"), ColorFilter.None),
        (T("Grayscale"), ColorFilter.Grayscale),
        (T("Inverted"), ColorFilter.Inverted),
        (T("Inverted grayscale"), ColorFilter.GrayscaleInverted),
        (T("Weak green (deuteranopia)"), ColorFilter.WeakGreen),
        (T("Weak red (protanopia)"), ColorFilter.WeakRed),
        (T("Weak blue (tritanopia)"), ColorFilter.WeakBlue)
    ];

    public IReadOnlyList<PreferenceRow> CreateVision() =>
    [
        new HeadingRow(T("Vision")),
        SwitchRow.Create(T("Windows animations"), () => options.Animations, value => options.Animations = value, T("Turn off if motion bothers you. The ones of Aura Dock are on the Aura Dock page.")),
        new ChoiceRow(T("Screen color filter"), () => Filters.Select(option => new ChoiceItem(option.Text, option.Filter == colors.Settings.Filter, () => EditAsync(settings => settings with { Filter = option.Filter }))).ToList(), T("Made by Aura Dock. It goes away when the dock closes.")),
        new SliderRow(T("Text cursor width"), 1, 20, " px", () => options.CaretWidth, value => options.CaretWidth = (int)value),
        new ChoiceRow(T("Time that notifications stay on the screen"), () => NotificationTimes.Append(options.NotificationSeconds).Distinct().Order().Select(seconds => new ChoiceItem(
            seconds < 60 ? $"{seconds} s" : $"{seconds / 60} min",
            seconds == options.NotificationSeconds,
            () => Task.Run(() => options.NotificationSeconds = seconds))).ToList())
    ];

    public IReadOnlyList<PreferenceRow> CreateTools() =>
    [
        new HeadingRow(T("Tools")),
        ActionRow.Open(T("Magnifier"), () => options.Open(AccessibilityTool.Magnifier), T("Win+Esc closes it.")),
        ActionRow.Open(T("Narrator"), () => options.Open(AccessibilityTool.Narrator), T("Reads the screen aloud. Win+Ctrl+Enter closes it.")),
        ActionRow.Open(T("On-screen keyboard"), () => options.Open(AccessibilityTool.ScreenKeyboard))
    ];

    private Task EditAsync(Func<ScreenColorSettings, ScreenColorSettings> change) => Task.Run(() => colors.Edit(change));
}
