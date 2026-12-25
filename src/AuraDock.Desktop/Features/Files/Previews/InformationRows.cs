using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AuraDock.Desktop.Features.Files.Previews;

// The body of the windows that tell the details of one item or of several.
internal sealed class InformationRows : StackPanel
{
    private const double LabelWidth = 116;

    public InformationRows(ImageSource? icon, string title)
    {
        Margin = new Thickness(28, 0, 28, 26);
        Children.Add(new Image { Source = icon, Width = 84, Height = 84, Margin = new Thickness(0, 0, 0, 10) });
        Children.Add(new TextBlock { Text = title, FontSize = 17, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 16) });
    }

    public void Add(string label, string value) => Add(label, new TextBlock { Text = value, TextWrapping = TextWrapping.Wrap });

    public void Add(string label, UIElement value)
    {
        var row = new Grid { Margin = new Thickness(0, 4, 0, 4) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(LabelWidth) });
        row.ColumnDefinitions.Add(new ColumnDefinition());
        Grid.SetColumn(value, 1);
        row.Children.Add(new TextBlock { Text = label, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Right, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 14, 0) });
        row.Children.Add(value);
        Children.Add(row);
    }
}
