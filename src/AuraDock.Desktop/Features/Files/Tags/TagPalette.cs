using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Files.Tags;

namespace AuraDock.Desktop.Features.Files.Tags;

internal static class TagPalette
{
    private static readonly Dictionary<TagColor, Brush> Brushes = new()
    {
        [TagColor.Red] = ThemeColors.ToBrush("#F0524F"),
        [TagColor.Orange] = ThemeColors.ToBrush("#F2943A"),
        [TagColor.Yellow] = ThemeColors.ToBrush("#EFC532"),
        [TagColor.Green] = ThemeColors.ToBrush("#5CBF5A"),
        [TagColor.Blue] = ThemeColors.ToBrush("#3D8BEB"),
        [TagColor.Purple] = ThemeColors.ToBrush("#AB62D3"),
        [TagColor.Gray] = ThemeColors.ToBrush("#939398")
    };

    public static Brush GetBrush(TagColor tag) => Brushes[tag];
}
