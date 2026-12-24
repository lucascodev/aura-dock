using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Domain.Common;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Previews;

namespace AuraDock.Desktop.Features.Windowing.Overview;

// The live copy is drawn by Windows over this window, so everything else stays around it.
internal sealed class OverviewItem
{
    private const double FrameRoom = 7;
    private const double IconSize = 24;
    private const double LabelGap = 10;

    private readonly Border frame;
    private readonly Border label;
    private readonly IWindowThumbnail? thumbnail;
    private readonly ScreenRect start;
    private readonly ScreenRect end;

    public OverviewItem(nint host, AppWindow window, ScreenRect start, ScreenRect end, ShellTheme theme, PopupBrushes brushes, IconLoader icons, IWindowThumbnails thumbnails, Action open, Action close, ScaledImage? picture = null)
    {
        Window = window;
        this.start = start;
        this.end = end;
        // A minimized window has nothing to show live, so the last picture of it takes the place.
        thumbnail = window.IsMinimized ? null : thumbnails.TryCreate(host, window.Handle);
        frame = new Border { CornerRadius = new CornerRadius(12), BorderThickness = new Thickness(4), BorderBrush = Brushes.Transparent, Background = CreateBackground(brushes, picture), Cursor = Cursors.Hand };
        label = CreateLabel(theme, brushes, icons, close);
        foreach (var part in new[] { frame, label })
        {
            part.MouseEnter += (_, _) => SetHighlighted(brushes.Accent);
            part.MouseLeave += (_, _) => SetHighlighted(Brushes.Transparent);
            part.MouseLeftButtonUp += (_, arguments) => Run(arguments, open);
            part.MouseDown += (_, arguments) =>
            {
                if (arguments.ChangedButton == MouseButton.Middle) Run(arguments, close);
            };
        }
    }

    private Brush CreateBackground(PopupBrushes brushes, ScaledImage? picture)
    {
        if (thumbnail is not null) return Brushes.Transparent;
        return Window.IsMinimized && picture is not null ? new ImageBrush(picture.Original) { Stretch = Stretch.Uniform } : brushes.Fill;
    }

    public AppWindow Window { get; }

    public IEnumerable<UIElement> Elements => [frame, label];

    // Progress goes from the place of the real window to the one in the overview, in pixels of the screen.
    public void Place(double progress, double scale, double opacity)
    {
        var bounds = new ScreenRect(Interpolation.Mix(start.Left, end.Left, progress), Interpolation.Mix(start.Top, end.Top, progress), Interpolation.Mix(start.Width, end.Width, progress), Interpolation.Mix(start.Height, end.Height, progress));
        thumbnail?.Place(bounds, opacity);
        frame.Width = (bounds.Width / scale) + (2 * FrameRoom);
        frame.Height = (bounds.Height / scale) + (2 * FrameRoom);
        Canvas.SetLeft(frame, (bounds.Left / scale) - FrameRoom);
        Canvas.SetTop(frame, (bounds.Top / scale) - FrameRoom);

        label.Opacity = progress * opacity;
        label.MaxWidth = Math.Max(120, bounds.Width / scale);
        label.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        Canvas.SetLeft(label, (bounds.CenterX / scale) - (label.DesiredSize.Width / 2));
        Canvas.SetTop(label, (bounds.Bottom / scale) + LabelGap);
    }

    public void Dispose() => thumbnail?.Dispose();

    private void SetHighlighted(Brush brush) => frame.BorderBrush = brush;

    private Border CreateLabel(ShellTheme theme, PopupBrushes brushes, IconLoader icons, Action close)
    {
        var icon = new ContentControl { Width = IconSize, Height = IconSize, Focusable = false, Margin = new Thickness(0, 0, 8, 0) };
        icons.Load(Window.ProcessPath, theme.Appearance, artwork => icon.Content = IconTileFactory.Create(artwork, theme, false));
        var glyph = new TextBlock { Text = "\uE711", FontFamily = GlyphText.Family, FontSize = 10, Margin = new Thickness(7) };
        var closeButton = new HoverButton(glyph, brushes.Fill, brushes.FillHover, 12, close) { ToolTip = T("Close window"), Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };

        var row = new DockPanel();
        DockPanel.SetDock(closeButton, System.Windows.Controls.Dock.Right);
        row.Children.Add(closeButton);
        row.Children.Add(icon);
        row.Children.Add(new TextBlock { Text = Window.Title, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis });
        return new Border { Child = row, Background = Brushes.Transparent, Cursor = Cursors.Hand };
    }

    private static void Run(MouseButtonEventArgs arguments, Action execute)
    {
        arguments.Handled = true;
        execute();
    }
}
