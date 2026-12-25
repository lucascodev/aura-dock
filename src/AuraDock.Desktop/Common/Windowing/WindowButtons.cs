using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Theming.Windowing;

namespace AuraDock.Desktop.Common.Windowing;

// Gives our own windows the same buttons that the headers of the apps get.
internal sealed class WindowButtons
{
    private static readonly string[] Symbols = ["M0,0 L8,8 M8,0 L0,8", "M0,7 L8,7", "M0.5,0.5 H7.5 V7.5 H0.5 Z"];
    private static readonly string[] Arrows = ["M0,0 L8,8 M8,0 L0,8", "M0,2 L4,6 L8,2", "M0,6 L4,2 L8,6"];

    private readonly Panel panel;
    private readonly List<Button> buttons;
    private readonly Thickness margin;
    private WindowButtonStyle style = WindowButtonStyle.Colors;

    // The buttons come in the order close, minimize and zoom, with the colors.
    public WindowButtons(Panel panel)
    {
        this.panel = panel;
        buttons = panel.Children.OfType<Button>().ToList();
        margin = panel.Margin;
    }

    public int Count => buttons.Count;
    public bool UsesSymbols => style != WindowButtonStyle.Colors;

    public void Apply(ShellTheme theme)
    {
        if (theme.Header.Buttons == style) return;
        style = theme.Header.Buttons;
        panel.Children.Clear();
        if (UsesSymbols) ShowSymbols();
        else ShowColors();
    }

    private void ShowColors()
    {
        foreach (var button in buttons)
        {
            button.Style = (Style)Application.Current.FindResource("WindowButton");
            button.ClearValue(ContentControl.ContentProperty);
            panel.Children.Add(button);
        }
        panel.Margin = margin;
        DockPanel.SetDock(panel, System.Windows.Controls.Dock.Left);
    }

    private void ShowSymbols()
    {
        var isBare = style == WindowButtonStyle.Arrows;
        // On this side, the close button is the last one and the others keep their order.
        foreach (var i in Enumerable.Range(1, buttons.Count - 1).Append(0))
        {
            buttons[i].Style = (Style)Application.Current.FindResource(isBare ? "ArrowWindowButton" : "SymbolWindowButton");
            buttons[i].Content = CreateGlyph((isBare ? Arrows : Symbols)[i]);
            panel.Children.Add(buttons[i]);
        }
        panel.Margin = new Thickness(8, 0, 10, 0);
        DockPanel.SetDock(panel, System.Windows.Controls.Dock.Right);
    }

    private static Path CreateGlyph(string shape)
    {
        var glyph = new Path { Data = Geometry.Parse(shape), StrokeThickness = 1.5, Width = 8, Height = 8, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        glyph.SetResourceReference(Shape.StrokeProperty, "Ink");
        return glyph;
    }
}
