using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Popups;

namespace AuraDock.Desktop.Common.Controls;

internal static class PanelButton
{
    private const double CornerRadius = 8;

    public static HoverButton Create(string text, PopupBrushes brushes, Action execute, bool isAccent = false)
    {
        var label = new TextBlock { Text = text, Margin = new Thickness(11, 5, 11, 5), HorizontalAlignment = HorizontalAlignment.Center };
        return new HoverButton(label, isAccent ? brushes.Accent : brushes.Fill, isAccent ? brushes.Accent : brushes.FillHover, CornerRadius, execute)
        {
            VerticalAlignment = VerticalAlignment.Center
        };
    }
}
