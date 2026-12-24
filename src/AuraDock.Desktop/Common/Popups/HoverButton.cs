using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace AuraDock.Desktop.Common.Popups;

internal sealed class HoverButton : Border
{
    private Brush normal;
    private Brush hover;
    private bool isHighlighted;

    public HoverButton(UIElement content, Brush normal, Brush hover, double cornerRadius, Action execute)
    {
        this.normal = normal;
        this.hover = hover;
        Child = content;
        Background = normal;
        CornerRadius = new CornerRadius(Math.Max(0, cornerRadius));
        MouseEnter += (_, _) => Background = this.hover;
        MouseLeave += (_, _) => Background = isHighlighted ? this.hover : this.normal;
        MouseLeftButtonUp += (_, arguments) => Run(arguments, execute);
    }

    public void SetBrushes(Brush newNormal, Brush newHover)
    {
        normal = newNormal;
        hover = newHover;
        Background = IsMouseOver || isHighlighted ? hover : normal;
    }

    public void SetHighlighted(bool value)
    {
        isHighlighted = value;
        Background = value || IsMouseOver ? hover : normal;
    }

    private static void Run(MouseButtonEventArgs arguments, Action execute)
    {
        arguments.Handled = true;
        execute();
    }
}
