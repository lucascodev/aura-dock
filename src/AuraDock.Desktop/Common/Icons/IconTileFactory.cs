using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Icons.Analysis;
using AuraDock.UseCases.Icons.Processing;
using AuraDock.UseCases.Launcher;

namespace AuraDock.Desktop.Common.Icons;

internal static class IconTileFactory
{
    private const double Canvas = 100;
    private const double TileInset = 4;
    private const double RoundedRadius = 22;
    private const double TileSize = Canvas - (2 * TileInset);
    private const double GlyphSize = 64;
    private const double RoundSize = 72;

    private static readonly string[] LauncherColors =
        ["#FF5F57", "#FF9F0A", "#FFD60A", "#30D158", "#40C8E0", "#0A84FF", "#5E5CE6", "#BF5AF2", "#FF375F"];

    public static FrameworkElement CreateLauncher(ShellTheme theme)
    {
        if (theme.Style == ShellStyle.Gnome) return Wrap(CreateDotGrid(theme));
        if (theme.Style == ShellStyle.Kde) return Wrap(CreateMenuRows(theme));
        var background = theme.Appearance.IconStyle is IconStyle.SingleColor or IconStyle.Glass
            ? CreateTileBrush(theme.Appearance, RgbColor.White)
            : CreateNeutralBrush();
        return Wrap(CreateTile(theme, background), CreateLauncherGrid(theme.Appearance.IconStyle));
    }

    public static FrameworkElement CreateTrash(bool isEmpty) =>
        Wrap(new Image { Width = 96, Height = 96, Source = TrashArtwork.Create(isEmpty) });

    public static FrameworkElement CreateFiles(ShellTheme theme)
    {
        var isBare = theme.Style != ShellStyle.Mac;
        var side = isBare ? 92 : 72;
        var folder = new Image { Width = side, Height = side, Source = FolderArtwork.Create(theme.Files.FolderColor) };
        if (isBare) return Wrap(folder);
        return Wrap(CreateTile(theme, CreateNeutralBrush()), folder);
    }

    public static FrameworkElement CreateTerminal(ShellTheme theme)
    {
        var background = theme.Appearance.IconStyle is IconStyle.SingleColor or IconStyle.Glass
            ? CreateTileBrush(theme.Appearance, RgbColor.White)
            : CreateGradient(new RgbColor(58, 58, 68), new RgbColor(18, 18, 24));
        var prompt = new Path { Data = Geometry.Parse("M0,0 L15,14 L0,28"), Stroke = ThemeColors.ToBrush("#5BD68A"), StrokeThickness = 6, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round, Width = 21, Height = 34, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(24, 28, 0, 0) };
        var cursor = new Rectangle { Width = 24, Height = 6, RadiusX = 3, RadiusY = 3, Fill = Brushes.White, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(50, 55, 0, 0) };
        return Wrap(CreateTile(theme, background), prompt, cursor);
    }

    public static FrameworkElement CreateSettings(ShellTheme theme) =>
        CreateGlyph(theme, "\uE713", new RgbColor(142, 142, 150), new RgbColor(72, 72, 78));

    public static FrameworkElement CreateOwn(OwnApp app, ShellTheme theme) => app switch
    {
        OwnApp.Terminal => CreateTerminal(theme),
        OwnApp.Files => CreateFiles(theme),
        OwnApp.Trash => CreateTrash(true),
        OwnApp.TaskManager => CreateGlyph(theme, "\uE9D9", new RgbColor(74, 194, 128), new RgbColor(24, 122, 84)),
        OwnApp.Wallpapers => CreateGlyph(theme, "\uE91B", new RgbColor(90, 178, 250), new RgbColor(34, 104, 206)),
        OwnApp.DockSettings => CreateGlyph(theme, "\uE790", new RgbColor(242, 132, 92), new RgbColor(208, 66, 38)),
        OwnApp.About => CreateGlyph(theme, "\uE7F4", new RgbColor(150, 134, 232), new RgbColor(88, 72, 186)),
        _ => CreateSettings(theme)
    };

    private static Viewbox CreateGlyph(ShellTheme theme, string glyph, RgbColor top, RgbColor bottom)
    {
        var background = theme.Appearance.IconStyle is IconStyle.SingleColor or IconStyle.Glass
            ? CreateTileBrush(theme.Appearance, RgbColor.White)
            : CreateGradient(top, bottom);
        var image = new Image { Width = GlyphSize, Height = GlyphSize, Source = GlyphArtwork.Create(glyph, "#FFFFFF") };
        return Wrap(CreateTile(theme, background), image);
    }

    public static FrameworkElement Create(IconArtwork? artwork, ShellTheme theme, bool allowsTile = true)
    {
        if (artwork is null) return Wrap(CreateTile(theme, CreateNeutralBrush()));
        var tile = new ScalingTile();
        var content = artwork.Analysis.Content;
        if (!allowsTile || theme.Dock.IconShape == IconShape.None) return Fill(tile, CreateImage(tile, artwork, content, TileSize));

        var edge = ThemeColors.ToBrush(artwork.Analysis.EdgeColor.ToHex());
        var keepsColors = theme.Appearance.IconStyle is IconStyle.Original or IconStyle.Gray;
        return artwork.Analysis.Silhouette switch
        {
            // The color behind fills the corners when the icon is rounder than the tile.
            IconSilhouette.Square => Fill(tile, CreateTile(theme, edge), CreateTile(theme, CreateArtworkBrush(tile, artwork, content))),
            IconSilhouette.Plate when keepsColors => Fill(tile, CreateTile(theme, edge), CreateImage(tile, artwork, content, TileSize - 2)),
            var silhouette => Fill(
                tile,
                CreateTile(theme, CreateTileBrush(theme.Appearance, artwork.Analysis.DominantColor)),
                CreateImage(tile, artwork, content, silhouette == IconSilhouette.Glyph ? GlyphSize : RoundSize))
        };
    }

    private static Viewbox Wrap(params UIElement[] layers) => Fill(new Viewbox(), layers);

    private static Viewbox Fill(Viewbox tile, params UIElement[] layers)
    {
        var canvas = new Grid { Width = Canvas, Height = Canvas };
        foreach (var layer in layers) canvas.Children.Add(layer);
        tile.Child = canvas;
        return tile;
    }

    private static Border CreateTile(ShellTheme theme, Brush background) => new()
    {
        Margin = new Thickness(TileInset),
        CornerRadius = new CornerRadius(theme.Dock.IconShape == IconShape.Circle ? (Canvas / 2) - TileInset : RoundedRadius),
        BorderThickness = new Thickness(1),
        BorderBrush = ThemeColors.ToBrush("#FFFFFF", 0.4),
        Background = background
    };

    private static Brush CreateTileBrush(AppearanceTheme appearance, RgbColor dominant) => appearance.IconStyle switch
    {
        IconStyle.Vivid => CreateGradient(dominant),
        IconStyle.SingleColor => CreateGradient(RgbColor.FromHex(appearance.IconColor)),
        IconStyle.Glass => ThemeColors.ToBrush("#FFFFFF", 0.25),
        _ => CreateNeutralBrush()
    };

    private static LinearGradientBrush CreateGradient(RgbColor color) =>
        CreateGradient(color.MixWith(RgbColor.White, 0.28), color.MixWith(RgbColor.Black, 0.14));

    private static LinearGradientBrush CreateNeutralBrush() => CreateGradient(new RgbColor(250, 250, 252), new RgbColor(201, 206, 216));

    private static LinearGradientBrush CreateGradient(RgbColor top, RgbColor bottom)
    {
        var brush = new LinearGradientBrush(ThemeColors.ToBrush(top.ToHex()).Color, ThemeColors.ToBrush(bottom.ToHex()).Color, 90);
        brush.Freeze();
        return brush;
    }

    private static ImageBrush CreateArtworkBrush(ScalingTile tile, IconArtwork artwork, IconBounds content)
    {
        // A thin crop leaves out the smoothed border of the icon, which would show as a light line.
        const double crop = 0.012;
        var brush = tile.CreateBrush(artwork.Scaled, TileSize / content.Side);
        brush.Viewbox = new Rect(content.Left + crop, content.Top + crop, content.Width - (2 * crop), content.Height - (2 * crop));
        return brush;
    }

    // Icons bring margins of different sizes, so the drawing itself is measured to give all of them the same weight.
    private static Rectangle CreateImage(ScalingTile tile, IconArtwork artwork, IconBounds content, double size)
    {
        var brush = tile.CreateBrush(artwork.Scaled, size / content.Side);
        brush.Viewbox = new Rect(content.SquareLeft, content.SquareTop, content.Side, content.Side);
        brush.Stretch = Stretch.Uniform;
        return new Rectangle { Width = size, Height = size, Fill = brush };
    }

    private static UniformGrid CreateDotGrid(ShellTheme theme)
    {
        var ink = GetInk(theme);
        var grid = new UniformGrid { Rows = 3, Columns = 3, Width = 62, Height = 62 };
        for (var i = 0; i < 9; i++) grid.Children.Add(new Ellipse { Margin = new Thickness(4), Fill = ink });
        return grid;
    }

    // A dot and a line for each row of the menu.
    private static StackPanel CreateMenuRows(ShellTheme theme)
    {
        const double thickness = 13;
        var ink = GetInk(theme);
        var rows = new StackPanel { Width = 74, VerticalAlignment = VerticalAlignment.Center };
        for (var i = 0; i < 3; i++)
        {
            var row = new DockPanel { Margin = new Thickness(0, i == 0 ? 0 : thickness, 0, 0) };
            row.Children.Add(new Ellipse { Width = thickness, Height = thickness, Fill = i == 0 ? ThemeColors.ToBrush(theme.Appearance.AccentColor) : ink });
            row.Children.Add(new Border { Height = thickness, CornerRadius = new CornerRadius(thickness / 2), Margin = new Thickness(11, 0, 0, 0), Background = ink });
            rows.Children.Add(row);
        }
        return rows;
    }

    private static Brush GetInk(ShellTheme theme) => RgbColor.FromHex(theme.Dock.TintColor).Luminance > 150 ? ThemeColors.ToBrush("#2E2E32") : Brushes.White;

    private static UniformGrid CreateLauncherGrid(IconStyle style)
    {
        var grid = new UniformGrid { Rows = 3, Columns = 3, Width = 62, Height = 62 };
        foreach (var color in LauncherColors)
        {
            grid.Children.Add(new Border
            {
                Margin = new Thickness(3),
                CornerRadius = new CornerRadius(4),
                Background = style switch
                {
                    IconStyle.Vivid or IconStyle.Original => ThemeColors.ToBrush(color),
                    IconStyle.Gray => ThemeColors.ToBrush("#8A8A90"),
                    _ => Brushes.White
                }
            });
        }
        return grid;
    }
}
