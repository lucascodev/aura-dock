using AuraDock.Domain.Terminal.Cells;

namespace AuraDock.UseCases.Terminal.Emulation;

internal static class StyleReader
{
    public static CellStyle Apply(CellStyle style, IReadOnlyList<int> codes)
    {
        if (codes.Count == 0) return CellStyle.Default;
        for (var i = 0; i < codes.Count; i++)
        {
            var code = codes[i];
            style = code switch
            {
                0 => CellStyle.Default,
                1 => Add(style, CellEffects.Bold),
                2 => Add(style, CellEffects.Dim),
                3 => Add(style, CellEffects.Italic),
                4 or 21 => Add(style, CellEffects.Underline),
                7 => Add(style, CellEffects.Inverse),
                8 => Add(style, CellEffects.Hidden),
                9 => Add(style, CellEffects.Strikethrough),
                22 => Remove(style, CellEffects.Bold | CellEffects.Dim),
                23 => Remove(style, CellEffects.Italic),
                24 => Remove(style, CellEffects.Underline),
                27 => Remove(style, CellEffects.Inverse),
                28 => Remove(style, CellEffects.Hidden),
                29 => Remove(style, CellEffects.Strikethrough),
                >= 30 and <= 37 => style with { Foreground = TerminalColor.FromIndex(code - 30) },
                38 => style with { Foreground = ReadColor(codes, ref i, style.Foreground) },
                39 => style with { Foreground = TerminalColor.Default },
                >= 40 and <= 47 => style with { Background = TerminalColor.FromIndex(code - 40) },
                48 => style with { Background = ReadColor(codes, ref i, style.Background) },
                49 => style with { Background = TerminalColor.Default },
                58 => SkipColor(codes, ref i, style),
                >= 90 and <= 97 => style with { Foreground = TerminalColor.FromIndex(code - 90 + 8) },
                >= 100 and <= 107 => style with { Background = TerminalColor.FromIndex(code - 100 + 8) },
                _ => style
            };
        }
        return style;
    }

    private static TerminalColor ReadColor(IReadOnlyList<int> codes, ref int index, TerminalColor current)
    {
        if (index + 2 < codes.Count && codes[index + 1] == 5)
        {
            index += 2;
            return TerminalColor.FromIndex(codes[index]);
        }
        if (index + 4 < codes.Count && codes[index + 1] == 2)
        {
            index += 4;
            return TerminalColor.FromRgb(codes[index - 2], codes[index - 1], codes[index]);
        }
        index = codes.Count;
        return current;
    }

    private static CellStyle SkipColor(IReadOnlyList<int> codes, ref int index, CellStyle style)
    {
        ReadColor(codes, ref index, TerminalColor.Default);
        return style;
    }

    private static CellStyle Add(CellStyle style, CellEffects effect) => style with { Effects = style.Effects | effect };

    private static CellStyle Remove(CellStyle style, CellEffects effect) => style with { Effects = style.Effects & ~effect };
}
