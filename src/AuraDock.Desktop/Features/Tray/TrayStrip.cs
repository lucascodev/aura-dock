using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Icons.Processing;
using AuraDock.UseCases.Tray;

namespace AuraDock.Desktop.Features.Tray;

internal sealed class TrayStrip : StackPanel
{
    private const double IconSize = 16;

    private readonly Style itemStyle;
    private IReadOnlyList<TrayIcon> shown = [];

    public TrayStrip(Style itemStyle)
    {
        this.itemStyle = itemStyle;
        Orientation = Orientation.Horizontal;
    }

    public event Action<TrayIcon, TrayClick, ScreenRect>? Clicked;
    public event Action<TrayIcon>? HideRequested;

    public void Show(IReadOnlyList<TrayIcon> icons)
    {
        if (icons.SequenceEqual(shown)) return;
        shown = icons;
        Children.Clear();
        foreach (var icon in icons) Children.Add(CreateItem(icon));
    }

    private Border CreateItem(TrayIcon icon)
    {
        var image = new Image { Width = IconSize, Height = IconSize, Source = ToImage(icon.Image!), VerticalAlignment = VerticalAlignment.Center };
        RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
        var name = icon.ToolTip.Length > 0 ? icon.ToolTip : icon.ProcessName;
        var item = new Border { Style = itemStyle, Padding = new Thickness(5, 0, 5, 0), Child = image, ToolTip = T($"{name}\nCtrl+click to hide") };
        item.MouseLeftButtonDown += (_, arguments) => OnPressed(item, icon, arguments);
        item.MouseLeftButtonUp += (_, _) => OnReleased(item, icon);
        item.MouseRightButtonUp += (_, _) => Clicked?.Invoke(icon, TrayClick.Right, GetPlace(item));
        return item;
    }

    private void OnPressed(Border item, TrayIcon icon, MouseButtonEventArgs arguments)
    {
        if (arguments.ClickCount == 2) Clicked?.Invoke(icon, TrayClick.Double, GetPlace(item));
    }

    private void OnReleased(Border item, TrayIcon icon)
    {
        if (Keyboard.Modifiers == ModifierKeys.Control) HideRequested?.Invoke(icon);
        else Clicked?.Invoke(icon, TrayClick.Left, GetPlace(item));
    }

    private static ScreenRect GetPlace(Border item)
    {
        var start = item.PointToScreen(new Point());
        var end = item.PointToScreen(new Point(item.ActualWidth, item.ActualHeight));
        return new ScreenRect(start.X, start.Y, end.X - start.X, end.Y - start.Y);
    }

    private static BitmapSource ToImage(IconPixels icon)
    {
        var bitmap = BitmapSource.Create(icon.Size, icon.Size, 96, 96, PixelFormats.Pbgra32, null, icon.PremultipliedBgra, icon.Size * 4);
        bitmap.Freeze();
        return bitmap;
    }
}
