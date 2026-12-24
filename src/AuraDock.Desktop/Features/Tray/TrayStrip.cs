using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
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

    public event Action<TrayIcon, TrayClick>? Clicked;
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
        var item = new Border { Style = itemStyle, Padding = new Thickness(5, 0, 5, 0), Child = image, ToolTip = $"{name}\nCtrl+clique para esconder" };
        item.MouseLeftButtonDown += (_, arguments) => OnPressed(icon, arguments);
        item.MouseLeftButtonUp += (_, _) => OnReleased(icon);
        item.MouseRightButtonUp += (_, _) => Clicked?.Invoke(icon, TrayClick.Right);
        return item;
    }

    private void OnPressed(TrayIcon icon, MouseButtonEventArgs arguments)
    {
        if (arguments.ClickCount == 2) Clicked?.Invoke(icon, TrayClick.Double);
    }

    private void OnReleased(TrayIcon icon)
    {
        if (Keyboard.Modifiers == ModifierKeys.Control) HideRequested?.Invoke(icon);
        else Clicked?.Invoke(icon, TrayClick.Left);
    }

    private static BitmapSource ToImage(IconPixels icon)
    {
        var bitmap = BitmapSource.Create(icon.Size, icon.Size, 96, 96, PixelFormats.Pbgra32, null, icon.PremultipliedBgra, icon.Size * 4);
        bitmap.Freeze();
        return bitmap;
    }
}
