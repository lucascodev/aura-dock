using AuraDock.Domain.Terminal.Cells;
using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.UseCases.Terminal.Options;

// The name goes to terminal.json, so it stays the same in every language. The title is what people see.
public sealed record TerminalScheme(string Name, string Title, string Background, string Foreground, string Cursor, string Selection, IReadOnlyList<string> Colors)
{
    private const int FirstCubeColor = 16;
    private const int FirstGray = 232;
    private static readonly int[] CubeLevels = [0, 95, 135, 175, 215, 255];

    // Order of the colors: black, red, green, yellow, blue, magenta, cyan and white, and then the bright ones.
    public static IReadOnlyList<TerminalScheme> All { get; } =
    [
        new("Aura", "Aura", "#15151B", "#E6E6EC", "#E4572E", "#4A4A5E", ["#2A2A33", "#FF6B6B", "#5BD68A", "#F5C55B", "#6CA8FF", "#C792EA", "#4FD6D2", "#D6D6DE", "#6C6C7A", "#FF8A8A", "#7FE8A6", "#FFD97F", "#93C0FF", "#DDB0F7", "#7FE9E5", "#FFFFFF"]),
        new("Meia-noite", T("Midnight"), "#0B1020", "#D5DCF0", "#7AA2FF", "#2B3A66", ["#1B2340", "#F2617A", "#63D297", "#F0B866", "#7AA2FF", "#B48CF2", "#57C7E3", "#C3CBE3", "#5B6A94", "#FF8398", "#86E8B2", "#FFD08A", "#9FBDFF", "#CDAEFF", "#82DDF2", "#FFFFFF"]),
        new("Fósforo", T("Phosphor"), "#120B03", "#FFB347", "#FFD08A", "#5A3A10", ["#3A2508", "#FF7A45", "#C8D65B", "#FFC04D", "#E0A050", "#FF9A5C", "#E8C070", "#FFCF87", "#8A5C20", "#FF9A70", "#DDEB7A", "#FFD67F", "#F5BD78", "#FFB788", "#FFDDA0", "#FFF0D0"]),
        new("Papel", T("Paper"), "#FAF8F3", "#2B2B33", "#E4572E", "#CFD8EA", ["#2B2B33", "#C5303C", "#2E7D46", "#9A6A00", "#2459B8", "#8A3FA8", "#13747D", "#6A6A74", "#8A8A94", "#DB4A55", "#3E9A5B", "#B98412", "#3E74D6", "#A45BC2", "#2A929C", "#2B2B33"])
    ];

    public static TerminalScheme Find(string name) => All.FirstOrDefault(scheme => scheme.Name == name) ?? All[0];

    public RgbColor Resolve(TerminalColor color, bool isBackground)
    {
        if (color.IsDefault) return RgbColor.FromHex(isBackground ? Background : Foreground);
        if (color.IsExact) return new RgbColor(color.Red, color.Green, color.Blue);
        if (color.Value < FirstCubeColor) return RgbColor.FromHex(Colors[color.Value]);
        if (color.Value >= FirstGray)
        {
            var level = 8 + ((color.Value - FirstGray) * 10);
            return new RgbColor(level, level, level);
        }
        var index = color.Value - FirstCubeColor;
        return new RgbColor(CubeLevels[index / 36], CubeLevels[index / 6 % 6], CubeLevels[index % 6]);
    }
}
