using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Popups;
using AuraDock.UseCases.Shell;

namespace AuraDock.Desktop.Features.Panels.QuickSettings;

// Round buttons over the sliders. The last one unfolds the ways to turn the computer off.
internal sealed class SystemRow : StackPanel
{
    private const double ButtonSize = 40;

    private readonly PopupBrushes brushes;
    private readonly Action close;

    public SystemRow(ISystemActions system, PopupBrushes brushes, IReadOnlyList<(string Text, Action Execute)> powerActions, Action close)
    {
        this.brushes = brushes;
        this.close = close;
        var power = CreatePower(powerActions);
        var row = new DockPanel { Margin = new Thickness(4, 0, 4, 6), LastChildFill = false };
        Add(row, System.Windows.Controls.Dock.Left, "\uE722", T("Take a screenshot"), CloseThen(() => system.OpenScreenCapture()));
        Add(row, System.Windows.Controls.Dock.Right, "\uE7E8", T("Shut down"), () => power.Visibility = power.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible);
        Add(row, System.Windows.Controls.Dock.Right, "\uE72E", T("Lock"), CloseThen(system.Lock));
        Add(row, System.Windows.Controls.Dock.Right, "\uE713", T("Settings"), CloseThen(() => system.OpenSettings()));
        Children.Add(row);
        Children.Add(power);
    }

    private Action CloseThen(Action execute) => () =>
    {
        close();
        execute();
    };

    private void Add(DockPanel row, System.Windows.Controls.Dock side, string glyph, string toolTip, Action execute)
    {
        var host = new Border { Width = ButtonSize, Height = ButtonSize, Child = GlyphText.Create(glyph, 15) };
        var button = new HoverButton(host, brushes.Fill, brushes.FillHover, ButtonSize / 2, execute) { ToolTip = toolTip, Margin = side == System.Windows.Controls.Dock.Left ? new Thickness(0, 0, 8, 0) : new Thickness(8, 0, 0, 0) };
        DockPanel.SetDock(button, side);
        row.Children.Add(button);
    }

    private Border CreatePower(IReadOnlyList<(string Text, Action Execute)> actions)
    {
        var list = new StackPanel();
        foreach (var (text, execute) in actions)
        {
            var label = new TextBlock { Text = text, Margin = new Thickness(14, 9, 14, 9) };
            list.Children.Add(new HoverButton(label, System.Windows.Media.Brushes.Transparent, brushes.FillHover, 10, CloseThen(execute)));
        }
        return new Border { Child = list, Background = brushes.Fill, CornerRadius = new CornerRadius(14), Padding = new Thickness(6), Margin = new Thickness(4, 2, 4, 8), Visibility = Visibility.Collapsed };
    }
}
