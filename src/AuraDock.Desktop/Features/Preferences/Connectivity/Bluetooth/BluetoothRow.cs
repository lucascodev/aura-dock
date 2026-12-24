using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.UseCases.Computer.Connectivity.Bluetooth;

namespace AuraDock.Desktop.Features.Preferences.Connectivity.Bluetooth;

internal static class BluetoothRow
{
    private const string ConnectedColor = "#30D158";
    private const double IconSize = 34;
    private const double DotSize = 8;

    public static Border Create(BluetoothItem item, string status, params FrameworkElement[] actions)
    {
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        foreach (var action in actions)
        {
            action.Margin = new Thickness(6, 0, 0, 0);
            buttons.Children.Add(action);
        }
        DockPanel.SetDock(buttons, System.Windows.Controls.Dock.Right);

        var layout = new DockPanel();
        layout.Children.Add(buttons);
        layout.Children.Add(CreateIcon(item.Kind));
        layout.Children.Add(CreateTexts(item, status));
        return new Border { Child = layout };
    }

    private static Border CreateIcon(BluetoothKind kind)
    {
        var icon = new Border
        {
            Width = IconSize,
            Height = IconSize,
            CornerRadius = new CornerRadius(IconSize / 2),
            Margin = new Thickness(0, 0, 12, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Child = GlyphText.Create(GetGlyph(kind), 16)
        };
        icon.SetResourceReference(Border.BackgroundProperty, "Fill");
        return icon;
    }

    private static StackPanel CreateTexts(BluetoothItem item, string status)
    {
        var line = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 0) };
        if (item.IsConnected)
        {
            var dot = new Ellipse { Width = DotSize, Height = DotSize, Margin = new Thickness(0, 1, 6, 0), Fill = ThemeColors.ToBrush(ConnectedColor), VerticalAlignment = VerticalAlignment.Center };
            line.Children.Add(dot);
        }
        line.Children.Add(new TextBlock { Text = status, FontSize = 12, Opacity = 0.7 });

        var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        texts.Children.Add(new TextBlock { Text = item.Name, TextTrimming = TextTrimming.CharacterEllipsis });
        texts.Children.Add(line);
        return texts;
    }

    private static string GetGlyph(BluetoothKind kind) => kind switch
    {
        BluetoothKind.Headphones => "\uE7F6",
        BluetoothKind.Speaker => "\uE7F5",
        BluetoothKind.Mouse => "\uE962",
        BluetoothKind.Keyboard => "\uE92E",
        BluetoothKind.Phone => "\uE8EA",
        BluetoothKind.Controller => "\uE7FC",
        BluetoothKind.Computer => "\uE977",
        _ => "\uE702"
    };
}
