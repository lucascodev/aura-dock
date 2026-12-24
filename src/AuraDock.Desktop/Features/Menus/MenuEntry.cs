namespace AuraDock.Desktop.Features.Menus;

internal sealed record MenuEntry(string Text, Action? Execute, string Gesture = "")
{
    public static MenuEntry Separator { get; } = new("", null);

    public bool IsSeparator => Execute is null;
}
