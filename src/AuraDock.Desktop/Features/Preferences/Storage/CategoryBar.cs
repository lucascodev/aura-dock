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
        [FileCategory.Programs] = (T("Programs and games"), "#0A84FF"),
        [FileCategory.Code] = (T("Code"), "#30D158"),
        [FileCategory.Disks] = (T("Virtual disks"), "#5E5CE6"),
        [FileCategory.Videos] = (T("Videos"), "#FF375F"),
        [FileCategory.Images] = (T("Pictures"), "#FF9F0A"),
        [FileCategory.Audio] = (T("Audio"), "#BF5AF2"),
        [FileCategory.Documents] = (T("Documents"), "#FFD60A"),
        [FileCategory.Archives] = (T("Archives and installers"), "#40C8E0"),
        [FileCategory.Other] = (T("Others"), "#8E8E93")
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
