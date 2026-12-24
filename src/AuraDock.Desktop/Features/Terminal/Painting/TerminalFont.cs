using System.Windows;
using System.Windows.Media;

namespace AuraDock.Desktop.Features.Terminal.Painting;

internal sealed class TerminalFont
{
    private const string LastResort = "Consolas";
    private readonly Dictionary<(bool IsBold, bool IsItalic), GlyphTypeface?> faces = [];

    public TerminalFont(string families, double size, double pixelsPerDip)
    {
        Size = size;
        PixelsPerDip = pixelsPerDip;
        var installed = Fonts.SystemFontFamilies.Select(family => family.Source).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var name = families.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).FirstOrDefault(installed.Contains) ?? LastResort;
        Family = new FontFamily(name);

        var regular = GetFace(false, false);
        var advance = regular is not null && regular.CharacterToGlyphMap.TryGetValue('M', out var glyph) ? regular.AdvanceWidths[glyph] : 0.55;
        // Whole pixels keep the letters sharp and the drawn boxes without gaps.
        CellWidth = Snap(advance * size);
        CellHeight = Math.Ceiling((regular?.Height ?? 1.2) * size * pixelsPerDip) / pixelsPerDip;
        Baseline = Snap((regular?.Baseline ?? 0.9) * size);
    }

    public FontFamily Family { get; }
    public double Size { get; }
    public double PixelsPerDip { get; }
    public double CellWidth { get; }
    public double CellHeight { get; }
    public double Baseline { get; }

    public GlyphTypeface? GetFace(bool isBold, bool isItalic)
    {
        if (faces.TryGetValue((isBold, isItalic), out var known)) return known;
        var typeface = CreateTypeface(isBold, isItalic);
        return faces[(isBold, isItalic)] = typeface.TryGetGlyphTypeface(out var face) ? face : null;
    }

    public Typeface CreateTypeface(bool isBold, bool isItalic) =>
        new(Family, isItalic ? FontStyles.Italic : FontStyles.Normal, isBold ? FontWeights.Bold : FontWeights.Normal, FontStretches.Normal);

    private double Snap(double value) => Math.Max(1, Math.Round(value * PixelsPerDip)) / PixelsPerDip;
}
