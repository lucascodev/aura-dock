using System.Windows.Media;
using AuraDock.Domain.Terminal.Cells;
using AuraDock.UseCases.Icons.Processing;
using AuraDock.UseCases.Terminal.Options;
using AuraDock.UseCases.Terminal.Plugins;

namespace AuraDock.Desktop.Features.Terminal.Painting;

internal sealed class TerminalPalette(TerminalScheme scheme)
{
    private const double GhostStrength = 0.42;
    private const double DimStrength = 0.6;
    private readonly Dictionary<RgbColor, SolidColorBrush> brushes = [];

    public Brush Ghost => GetBrush(Fade(RgbColor.FromHex(scheme.Foreground), GhostStrength));
    public Brush Cursor => GetBrush(RgbColor.FromHex(scheme.Cursor));
    public Brush CursorText => GetBrush(RgbColor.FromHex(scheme.Background));
    public Brush Selection => GetBrush(RgbColor.FromHex(scheme.Selection));
    public Brush Running => GetIndexed(3);
    public Brush Succeeded => GetIndexed(2);
    public Brush Failed => GetIndexed(1);

    // The background is null when it is the one of the window, which is already there and may be translucent.
    public (Brush Text, Brush? Background) GetBrushes(CellStyle style)
    {
        var isInverse = style.Effects.HasFlag(CellEffects.Inverse);
        var text = scheme.Resolve(style.Foreground, false);
        var background = scheme.Resolve(style.Background, true);
        if (isInverse) (text, background) = (background, text);
        if (style.Effects.HasFlag(CellEffects.Dim)) text = text.MixWith(background, 1 - DimStrength);
        if (style.Effects.HasFlag(CellEffects.Hidden)) text = background;
        return (GetBrush(text), style.Background.IsDefault && !isInverse ? null : GetBrush(background));
    }

    public Brush GetHighlight(HighlightKind kind) => kind switch
    {
        HighlightKind.KnownCommand => GetIndexed(2),
        HighlightKind.Command => GetIndexed(3),
        HighlightKind.Option => GetIndexed(6),
        HighlightKind.Text => GetIndexed(11),
        HighlightKind.Variable => GetIndexed(5),
        HighlightKind.Operator => GetIndexed(12),
        HighlightKind.Number => GetIndexed(13),
        _ => GetIndexed(8)
    };

    private Brush GetIndexed(int index) => GetBrush(scheme.Resolve(TerminalColor.FromIndex(index), false));

    private RgbColor Fade(RgbColor color, double strength) => color.MixWith(RgbColor.FromHex(scheme.Background), 1 - strength);

    private SolidColorBrush GetBrush(RgbColor color)
    {
        if (brushes.TryGetValue(color, out var known)) return known;
        // Exact colors can be millions, as in an image drawn with text.
        if (brushes.Count > 4096) brushes.Clear();
        var brush = new SolidColorBrush(Color.FromRgb((byte)color.Red, (byte)color.Green, (byte)color.Blue));
        brush.Freeze();
        return brushes[color] = brush;
    }
}
