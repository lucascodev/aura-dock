using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;
using AuraDock.UseCases.Terminal.Commands;

namespace AuraDock.Desktop.Features.Terminal.Assistance;

internal sealed class HistoryPalette : Border
{
    private const int MaximumResults = 200;

    private readonly CommandHistory history;
    private readonly TextBox query = new TextBox { Margin = new Thickness(0, 0, 0, 8) }.WithPlaceholder("Buscar no histórico de comandos");
    private readonly ListBox results = new() { Background = Brushes.Transparent, BorderThickness = new Thickness(0), MaxHeight = 260 };

    public HistoryPalette(CommandHistory history)
    {
        this.history = history;
        Visibility = Visibility.Collapsed;
        VerticalAlignment = VerticalAlignment.Bottom;
        MaxWidth = 760;
        Margin = new Thickness(24);
        Padding = new Thickness(12);
        CornerRadius = new CornerRadius(12);
        BorderThickness = new Thickness(1);
        SetResourceReference(BorderBrushProperty, "Divider");
        SetResourceReference(BackgroundProperty, "Panel");

        query.SetResourceReference(StyleProperty, "Field");
        results.SetResourceReference(ItemsControl.ItemContainerStyleProperty, "RowContainer");
        ScrollViewer.SetHorizontalScrollBarVisibility(results, ScrollBarVisibility.Disabled);
        var layout = new StackPanel();
        layout.Children.Add(query);
        layout.Children.Add(results);
        Child = layout;

        query.TextChanged += (_, _) => Render();
        PreviewKeyDown += OnKeyDown;
        results.MouseDoubleClick += (_, _) => Choose();
    }

    public event Action<string>? Chosen;
    public event Action? Closed;

    public void Open(string text)
    {
        Visibility = Visibility.Visible;
        query.Text = text;
        Render();
        query.Focus();
        query.SelectAll();
    }

    public void Close()
    {
        if (Visibility != Visibility.Visible) return;
        Visibility = Visibility.Collapsed;
        Closed?.Invoke();
    }

    private void Render()
    {
        results.ItemsSource = history.Search(query.Text, MaximumResults).Select(entry => entry.Text).ToList();
        results.SelectedIndex = 0;
    }

    private void Choose()
    {
        var text = results.SelectedItem as string;
        Close();
        if (text is not null) Chosen?.Invoke(text);
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        switch (arguments.Key)
        {
            case Key.Escape: Close(); break;
            case Key.Enter: Choose(); break;
            case Key.Down: Move(1); break;
            case Key.Up: Move(-1); break;
            case Key.R when Keyboard.Modifiers == ModifierKeys.Control: Move(1); break;
            default: return;
        }
        arguments.Handled = true;
    }

    private void Move(int step)
    {
        if (results.Items.Count == 0) return;
        results.SelectedIndex = Math.Clamp(results.SelectedIndex + step, 0, results.Items.Count - 1);
        results.ScrollIntoView(results.SelectedItem);
    }
}
