using System.Globalization;

namespace AuraDock.Domain.Theming.Windowing;

public sealed record HeaderColors(string Background, string Text)
{
    private const double LightThreshold = 150;

    public static HeaderColors From(ShellTheme theme)
    {
        var header = theme.Header;
        var background = header.BackgroundColor != HeaderTheme.AutomaticColor
            ? header.BackgroundColor
            : theme.Files.Mode == ColorMode.Dark ? "#2A2A2E" : "#ECEBEA";
        var text = header.TextColor != HeaderTheme.AutomaticColor
            ? header.TextColor
            : IsLight(background) ? "#1E1E22" : "#FFFFFF";
        return new HeaderColors(background, text);
    }

    private static bool IsLight(string color) =>
        (0.299 * Channel(color, 1)) + (0.587 * Channel(color, 3)) + (0.114 * Channel(color, 5)) > LightThreshold;

    private static int Channel(string color, int start) => int.Parse(color.AsSpan(start, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
}
