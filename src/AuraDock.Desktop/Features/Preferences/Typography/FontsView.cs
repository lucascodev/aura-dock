using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;

namespace AuraDock.Desktop.Features.Preferences.Typography;

internal sealed class FontsView : DockPanel
{
    private static string DefaultSample => T("The quick brown fox jumps over the lazy dog. 0123456789 {} => !=");

    private readonly IReadOnlyList<string> names;
    private readonly TextBox search = new TextBox { MinWidth = 180 }.WithPlaceholder(T("Search font"));
    private readonly TextBox sample = new TextBox { Text = DefaultSample, Margin = new Thickness(0, 0, 0, 10) }.WithPlaceholder(T("Type a sample text"));
    private readonly TextBlock status = new() { FontSize = 12, Opacity = 0.7, Margin = new Thickness(0, 8, 0, 0) };
    private readonly ListBox list = new() { Background = Brushes.Transparent, BorderThickness = new Thickness(0), HorizontalContentAlignment = HorizontalAlignment.Stretch };

    public FontsView()
    {
        Margin = new Thickness(24, 14, 16, 12);
        names = Fonts.SystemFontFamilies.Select(font => font.Source).Order(StringComparer.CurrentCultureIgnoreCase).ToList();
        search.SetResourceReference(StyleProperty, "Field");
        sample.SetResourceReference(StyleProperty, "Field");
        search.Margin = new Thickness(0, 0, 0, 10);
        list.SetResourceReference(ItemsControl.ItemContainerStyleProperty, "RowContainer");
        list.ItemTemplate = CreateTemplate();
        ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Disabled);

        SetDock(search, System.Windows.Controls.Dock.Top);
        SetDock(sample, System.Windows.Controls.Dock.Top);
        SetDock(status, System.Windows.Controls.Dock.Bottom);
        Children.Add(search);
        Children.Add(sample);
        Children.Add(status);
        Children.Add(list);
        search.TextChanged += (_, _) => Render();
        Render();
    }

    private void Render()
    {
        var visible = names.Where(name => name.Contains(search.Text.Trim(), StringComparison.CurrentCultureIgnoreCase)).ToList();
        list.ItemsSource = visible;
        status.Text = visible.Count == 1 ? T("1 font") : T($"{visible.Count} fonts");
    }

    private DataTemplate CreateTemplate()
    {
        var title = new FrameworkElementFactory(typeof(TextBlock));
        title.SetBinding(TextBlock.TextProperty, new Binding());
        title.SetValue(TextBlock.FontSizeProperty, 12.0);
        title.SetValue(OpacityProperty, 0.65);

        var text = new FrameworkElementFactory(typeof(TextBlock));
        text.SetBinding(TextBlock.TextProperty, new Binding(nameof(TextBox.Text)) { Source = sample });
        text.SetBinding(TextBlock.FontFamilyProperty, new Binding { Converter = new FontNameConverter() });
        text.SetValue(TextBlock.FontSizeProperty, 21.0);
        text.SetValue(TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis);

        var panel = new FrameworkElementFactory(typeof(StackPanel));
        panel.AppendChild(title);
        panel.AppendChild(text);
        return new DataTemplate { VisualTree = panel };
    }
}
