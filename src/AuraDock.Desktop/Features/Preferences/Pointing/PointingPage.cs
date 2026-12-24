using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Accessibility;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Pointing;

internal sealed class PointingPage(PointingServices services, IAccessibilityOptions accessibility, PageContext page) : IPreferencePage
{
    private readonly PointerRows pointer = new(services.Color, page.Theme, page.Owner);
    private readonly LayoutRows layouts = new(services.Layouts);
    private readonly KeyAssistanceRows assistance = new(accessibility);

    public PreferencePage Create() => new(T("Mouse and keyboard"), "\uE962", "#636366", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new HeadingRow("Mouse"),
        new SliderRow(T("Pointer speed"), 1, 20, "", () => services.Input.PointerSpeed, value => services.Input.PointerSpeed = (int)value),
        SwitchRow.Create(T("Pointer acceleration"), () => services.Input.PointerAcceleration, value => services.Input.PointerAcceleration = value, T("Many people turn it off for games.")),
        new SliderRow(T("Lines per turn of the wheel"), 1, 20, "", () => services.Input.ScrollLines, value => services.Input.ScrollLines = (int)value),
        SwitchRow.Create(T("Swap the left and right buttons"), () => services.Input.SwapsButtons, value => services.Input.SwapsButtons = value),
        new SliderRow(T("Pointer size"), 1, 15, "", () => services.Input.PointerSize, value => services.Input.PointerSize = (int)value),
        SwitchRow.Create(T("Show the pointer when Ctrl is pressed"), () => services.Input.FindsPointerWithControl, value => services.Input.FindsPointerWithControl = value, T("A circle appears around it.")),
        SwitchRow.Create(T("Hide the pointer while typing"), () => services.Input.HidesPointerWhileTyping, value => services.Input.HidesPointerWhileTyping = value),
        pointer.Create(),
        page.Link("Touchpad", "devices-touchpad"),
        new HeadingRow(T("Keyboard")),
        new SliderRow(T("Repeat speed"), 0, 31, "", () => services.Input.KeyRepeatSpeed, value => services.Input.KeyRepeatSpeed = (int)value),
        new ChoiceRow(T("Wait before repeating"), () => CreateDelays().ToList()),
        layouts.Create(),
        page.CreateSwitch(T("Suggestions while typing"), WindowsSwitch.TypingSuggestions),
        page.CreateSwitch(T("Correct mistakes automatically"), WindowsSwitch.Autocorrection, T("In the apps that use the correction of Windows.")),
        page.CreateSwitch(T("Underline misspelled words"), WindowsSwitch.Spelling),
        ..assistance.Create(),
        new HeadingRow(T("More options")),
        page.Link(T("Other languages and layouts"), "regionlanguage")
    ];

    private IEnumerable<ChoiceItem> CreateDelays()
    {
        string[] names = [T("Short"), T("Medium"), T("Long"), T("Very long")];
        var current = services.Input.KeyRepeatDelay;
        return names.Select((name, index) => new ChoiceItem(name, index == current, () => RowActions.Run(() => services.Input.KeyRepeatDelay = index)));
    }
}
