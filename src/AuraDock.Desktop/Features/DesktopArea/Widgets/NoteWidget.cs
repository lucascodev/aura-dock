using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Popups;

namespace AuraDock.Desktop.Features.DesktopArea.Widgets;

internal sealed class NoteWidget : DockPanel
{
    private const int MaximumLength = 20_000;

    public NoteWidget(string text, double height, PopupBrushes brushes, Action<string> changed)
    {
        Height = height;
        var title = new TextBlock { Text = T("Note"), FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 6) };
        var input = new TextBox
        {
            Text = text,
            MaxLength = MaximumLength,
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(0),
            Margin = new Thickness(-2, 0, -4, 0),
            Foreground = brushes.Text,
            CaretBrush = brushes.Text,
            SelectionBrush = brushes.Accent,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto
        };
        var placeholder = new TextBlock { Text = T("Write a note…"), Foreground = brushes.Text, Opacity = 0.5, IsHitTestVisible = false };
        input.TextChanged += (_, _) =>
        {
            ShowPlaceholder();
            changed(input.Text);
        };
        ShowPlaceholder();
        SetDock(title, System.Windows.Controls.Dock.Top);
        Children.Add(title);
        var layers = new Grid();
        layers.Children.Add(placeholder);
        layers.Children.Add(input);
        Children.Add(layers);

        void ShowPlaceholder() => placeholder.Visibility = input.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
    }
}
