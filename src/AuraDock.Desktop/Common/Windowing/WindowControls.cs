using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using AuraDock.Domain.Theming.Windowing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Windowing;

// Gives our own windows the same buttons that the headers of the apps get.
internal static class WindowControls
{
    private const double ButtonRoom = 32;
    private const double HeaderHeight = 52;
    private static readonly string[] Symbols = ["M0,0 L8,8 M8,0 L0,8", "M0,7 L8,7", "M0.5,0.5 H7.5 V7.5 H0.5 Z"];
    private static readonly string[] Arrows = ["M0,0 L8,8 M8,0 L0,8", "M0,2 L4,6 L8,2", "M0,6 L4,2 L8,6"];

    // The buttons come in the order close, minimize and zoom.
    public static bool UseSymbols(Panel buttons, ShellTheme theme)
    {
        if (theme.Header.Buttons == WindowButtonStyle.Colors) return false;
        var isBare = theme.Header.Buttons == WindowButtonStyle.Arrows;
        var ordered = buttons.Children.OfType<Button>().ToList();
        buttons.Children.Clear();
        // On this side, the close button is the last one and the others keep their order.
        foreach (var i in Enumerable.Range(1, ordered.Count - 1).Append(0))
        {
            ordered[i].Style = (Style)Application.Current.FindResource(isBare ? "ArrowWindowButton" : "SymbolWindowButton");
            ordered[i].Content = CreateGlyph((isBare ? Arrows : Symbols)[i]);
            buttons.Children.Add(ordered[i]);
        }
        buttons.Margin = new Thickness(8, 0, 10, 0);
        DockPanel.SetDock(buttons, System.Windows.Controls.Dock.Right);
        return true;
    }

    // Windows with a sidebar keep the buttons over it. With symbols they move to the other corner and a title takes their place.
    public static void MoveFromSidebar(Window window, ShellTheme theme, Border sidebarHandle, Border toolbar)
    {
        if (window.Content is not Grid root || sidebarHandle.Child is not Panel buttons || !UseSymbols(buttons, theme)) return;
        sidebarHandle.Child = new TextBlock { Text = window.Title, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        buttons.HorizontalAlignment = HorizontalAlignment.Right;
        buttons.VerticalAlignment = VerticalAlignment.Top;
        buttons.Height = HeaderHeight;
        Grid.SetColumnSpan(buttons, Math.Max(1, root.ColumnDefinitions.Count));
        root.Children.Add(buttons);
        toolbar.Padding = new Thickness(0, 0, (buttons.Children.Count * ButtonRoom) + 6, 0);
    }

    private static Path CreateGlyph(string shape)
    {
        var glyph = new Path { Data = Geometry.Parse(shape), StrokeThickness = 1.5, Width = 8, Height = 8, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        glyph.SetResourceReference(Shape.StrokeProperty, "Ink");
        return glyph;
    }
}
