namespace AuraDock.UseCases.Computer.Accessibility;

public interface IAccessibilityOptions
{
    bool Animations { get; set; }
    int NotificationSeconds { get; set; }
    int CaretWidth { get; set; }
    bool StickyKeys { get; set; }
    bool StickyKeysShortcut { get; set; }
    bool FilterKeys { get; set; }
    bool FilterKeysShortcut { get; set; }
    bool ToggleKeysSound { get; set; }
    void Open(AccessibilityTool tool);
}
