using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Dialogs;

internal sealed class PasswordPromptWindow : PromptWindow
{
    private const double PromptWidth = 420;
    private readonly PasswordBox input = new() { FontSize = 14, Background = Brushes.Transparent, BorderThickness = new Thickness(0), VerticalContentAlignment = VerticalAlignment.Center };

    public PasswordPromptWindow(string title, string message, ShellTheme theme) : base(title, theme, PromptWidth)
    {
        input.SetResourceReference(ForegroundProperty, "Ink");
        input.SetResourceReference(PasswordBox.CaretBrushProperty, "Ink");
        var field = new Border { Child = input, CornerRadius = new CornerRadius(8), Height = 32, Padding = new Thickness(9, 0, 9, 0) };
        field.SetResourceReference(BackgroundProperty, "Fill");
        SetContent(T("Connect"), new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap, Opacity = 0.75, Margin = new Thickness(0, 0, 0, 10) }, field);
        Loaded += (_, _) => input.Focus();
    }

    public string Value => input.Password;
}
