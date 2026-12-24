using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Common.Popups;

namespace AuraDock.Desktop.Features.Launcher;

internal sealed class SearchBox : Border
{
    private readonly TextBox input;
    private readonly TextBlock placeholder;

    public SearchBox(PopupBrushes brushes, string hint)
    {
        input = new TextBox
        {
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Foreground = brushes.Text,
            CaretBrush = brushes.Text,
            FontSize = 15
        };
        placeholder = new TextBlock
        {
            Text = hint,
            Foreground = brushes.Text,
            Opacity = 0.6,
            FontSize = 15,
            Margin = new Thickness(3, 0, 0, 0),
            IsHitTestVisible = false
        };

        var layers = new Grid();
        layers.Children.Add(placeholder);
        layers.Children.Add(input);

        Child = layers;
        Width = 320;
        Padding = new Thickness(14, 8, 14, 8);
        Margin = new Thickness(0, 0, 0, 24);
        CornerRadius = new CornerRadius(18);
        Background = brushes.Fill;
        BorderBrush = brushes.Divider;
        BorderThickness = new Thickness(1);
        HorizontalAlignment = HorizontalAlignment.Center;

        input.TextChanged += (_, _) => OnTextChanged();
        input.PreviewKeyDown += OnKeyDown;
        MouseLeftButtonDown += (_, _) => FocusInput();
    }

    public event Action<string>? QueryChanged;
    public event Action? Submitted;

    // For a panel, where the search is the header.
    public void FillWidth(double cornerRadius)
    {
        const double tallestRadius = 18;
        Width = double.NaN;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        CornerRadius = new CornerRadius(Math.Min(tallestRadius, cornerRadius));
        Margin = new Thickness(0, 0, 0, 14);
    }

    public void FocusInput() => input.Focus();

    private void OnTextChanged()
    {
        placeholder.Visibility = input.Text.Length == 0 ? Visibility.Visible : Visibility.Hidden;
        QueryChanged?.Invoke(input.Text);
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        if (arguments.Key != Key.Enter) return;
        arguments.Handled = true;
        Submitted?.Invoke();
    }
}
