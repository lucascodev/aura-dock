using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AuraDock.Desktop.Common.Controls;

namespace AuraDock.Desktop.Features.Terminal.Assistance;

internal sealed class FindBar : Border
{
    private readonly TextBox query = new TextBox { Width = 220, ToolTip = T("Enter searches up, Shift + Enter searches down") }.WithPlaceholder(T("Search in the terminal"));

    public FindBar()
    {
        Visibility = Visibility.Collapsed;
        HorizontalAlignment = HorizontalAlignment.Right;
        VerticalAlignment = VerticalAlignment.Top;
        Margin = new Thickness(0, 8, 20, 0);
        Padding = new Thickness(8);
        CornerRadius = new CornerRadius(10);
        BorderThickness = new Thickness(1);
        SetResourceReference(BorderBrushProperty, "Divider");
        SetResourceReference(BackgroundProperty, "Panel");
        query.SetResourceReference(StyleProperty, "Field");
        Child = query;
        query.TextChanged += (_, _) => Searched?.Invoke(query.Text, true, true);
        PreviewKeyDown += OnKeyDown;
    }

    // The text, whether it goes up, and whether it is a new search.
    public event Action<string, bool, bool>? Searched;
    public event Action? Closed;

    public void Open()
    {
        Visibility = Visibility.Visible;
        query.Focus();
        query.SelectAll();
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        if (arguments.Key == Key.Enter)
        {
            Searched?.Invoke(query.Text, Keyboard.Modifiers != ModifierKeys.Shift, false);
        }
        else if (arguments.Key == Key.Escape)
        {
            Visibility = Visibility.Collapsed;
            Closed?.Invoke();
        }
        else
        {
            return;
        }
        arguments.Handled = true;
    }
}
