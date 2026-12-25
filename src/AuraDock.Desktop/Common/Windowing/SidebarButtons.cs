using System.Windows;
using System.Windows.Controls;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Windowing;

// Windows with a sidebar keep the buttons over it. With symbols they move to the other corner and a title takes their place.
internal sealed class SidebarButtons
{
    private const double ButtonRoom = 32;
    private const double HeaderHeight = 52;

    private readonly Grid root;
    private readonly Border handle;
    private readonly Border toolbar;
    private readonly Panel panel;
    private readonly WindowButtons buttons;
    private readonly TextBlock title;

    public SidebarButtons(Window window, Border handle, Border toolbar)
    {
        this.handle = handle;
        this.toolbar = toolbar;
        root = (Grid)window.Content;
        panel = (Panel)handle.Child;
        buttons = new WindowButtons(panel);
        title = new TextBlock { Text = window.Title, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
    }

    private bool IsInCorner => handle.Child == title;

    public void Apply(ShellTheme theme)
    {
        buttons.Apply(theme);
        if (buttons.UsesSymbols == IsInCorner) return;
        if (buttons.UsesSymbols) MoveToCorner();
        else ReturnToSidebar();
    }

    private void MoveToCorner()
    {
        handle.Child = title;
        panel.HorizontalAlignment = HorizontalAlignment.Right;
        panel.VerticalAlignment = VerticalAlignment.Top;
        panel.Height = HeaderHeight;
        Grid.SetColumnSpan(panel, Math.Max(1, root.ColumnDefinitions.Count));
        root.Children.Add(panel);
        toolbar.Padding = new Thickness(0, 0, (buttons.Count * ButtonRoom) + 6, 0);
    }

    private void ReturnToSidebar()
    {
        root.Children.Remove(panel);
        panel.ClearValue(FrameworkElement.HorizontalAlignmentProperty);
        panel.ClearValue(FrameworkElement.HeightProperty);
        panel.VerticalAlignment = VerticalAlignment.Center;
        handle.Child = panel;
        toolbar.ClearValue(Border.PaddingProperty);
    }
}
