using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Storage.Analysis;

namespace AuraDock.Desktop.Features.Preferences.Storage;

internal sealed class CategoryBar : StackPanel
{
    private const double BarHeight = 16;
    private const double DotSize = 9;
    private const double SmallestShare = 0.004;

    private static readonly Dictionary<FileCategory, (string Name, string Color)> Looks = new()
    {
        [FileCategory.Programs] = ("Programas e jogos", "#0A84FF"),
        [FileCategory.Code] = ("Código", "#30D158"),
        [FileCategory.Disks] = ("Discos virtuais", "#5E5CE6"),
        [FileCategory.Videos] = ("Vídeos", "#FF375F"),
        [FileCategory.Images] = ("Imagens", "#FF9F0A"),
        [FileCategory.Audio] = ("Áudio", "#BF5AF2"),
        [FileCategory.Documents] = ("Documentos", "#FFD60A"),
        [FileCategory.Archives] = ("Compactados e instaladores", "#40C8E0"),
        [FileCategory.Other] = ("Outros", "#8E8E93")
    };

    public CategoryBar(IReadOnlyList<CategoryUsage> usages)
    {
        var total = Math.Max(1, usages.Sum(usage => usage.Bytes));
        var bar = new Grid { Height = BarHeight, ClipToBounds = true };
        var legend = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
        foreach (var usage in usages)
        {
            var (name, color) = Looks[usage.Category];
            legend.Children.Add(CreateLegend($"{name}: {FileSizeFormatter.Format(usage.Bytes)}", color));
            if ((double)usage.Bytes / total < SmallestShare) continue;
            var part = new Border { Background = ThemeColors.ToBrush(color), Margin = new Thickness(0, 0, 1, 0), ToolTip = $"{name}: {FileSizeFormatter.Format(usage.Bytes)}" };
            Grid.SetColumn(part, bar.ColumnDefinitions.Count);
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(usage.Bytes, GridUnitType.Star) });
            bar.Children.Add(part);
        }
        Children.Add(new Border { CornerRadius = new CornerRadius(4), Child = bar });
        Children.Add(legend);
    }

    private static StackPanel CreateLegend(string text, string color)
    {
        var item = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 16, 4) };
        item.Children.Add(new Ellipse { Width = DotSize, Height = DotSize, Fill = ThemeColors.ToBrush(color), Margin = new Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center });
        item.Children.Add(new TextBlock { Text = text, FontSize = 12, Opacity = 0.85 });
        return item;
    }
}
