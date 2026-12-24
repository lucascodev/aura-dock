using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Features.Files.Previews;
using AuraDock.UseCases.Wallpapers;

namespace AuraDock.Desktop.Features.Preferences.Wallpapers;

internal sealed class WallpaperCard : StackPanel
{
    private const double CardWidth = 200;
    private const double CardHeight = 84;
    private const int ThumbnailWidth = 400;

    public WallpaperCard(Wallpaper wallpaper, string badge, Action choose, Action? remove)
    {
        Width = CardWidth;
        Margin = new Thickness(0, 0, 12, 14);
        Cursor = Cursors.Hand;
        ToolTip = badge.Length > 0 ? $"{wallpaper.Name} ({badge})" : wallpaper.Name;

        var image = new Border { Height = CardHeight, CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(badge.Length > 0 ? 3 : 1) };
        image.SetResourceReference(Border.BorderBrushProperty, badge.Length > 0 ? "Accent" : "Divider");
        Children.Add(image);

        var line = new DockPanel { Margin = new Thickness(2, 5, 2, 0) };
        if (remove is not null) line.Children.Add(CreateRemove(remove));
        if (badge.Length > 0)
        {
            var mark = new TextBlock { Text = badge, FontSize = 12, FontWeight = FontWeights.SemiBold, Margin = new Thickness(6, 0, 0, 0) };
            DockPanel.SetDock(mark, System.Windows.Controls.Dock.Right);
            line.Children.Add(mark);
        }
        line.Children.Add(new TextBlock { Text = wallpaper.Name, FontSize = 12, Opacity = 0.8, TextTrimming = TextTrimming.CharacterEllipsis });
        Children.Add(line);

        MouseLeftButtonUp += (_, _) => choose();
        Loaded += async (_, _) =>
        {
            if (await ThumbnailLoader.LoadAsync(wallpaper.Path, ThumbnailWidth) is { } picture) image.Background = new ImageBrush(picture) { Stretch = Stretch.UniformToFill };
        };
    }

    private static TextBlock CreateRemove(Action remove)
    {
        var button = new TextBlock { Text = "\uE74D", FontFamily = GlyphText.Family, FontSize = 12, Opacity = 0.7, Margin = new Thickness(8, 1, 0, 0), ToolTip = T("Take out of the gallery") };
        DockPanel.SetDock(button, System.Windows.Controls.Dock.Right);
        button.MouseLeftButtonUp += (_, arguments) =>
        {
            arguments.Handled = true;
            remove();
        };
        return button;
    }
}
