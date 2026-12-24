namespace AuraDock.Desktop.Features.Menus;

internal sealed record MenuEntry(string Text, Action? Execute, string Gesture = "")
{
    public static MenuEntry Separator { get; } = new("", null);

    // A row of colors in the place of the text.
    public IReadOnlyList<MenuChoice> Choices { get; init; } = [];

    public bool IsSeparator => Execute is null && Choices.Count == 0;
}
