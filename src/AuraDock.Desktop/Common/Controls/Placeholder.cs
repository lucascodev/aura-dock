using System.Windows;
using System.Windows.Controls;

namespace AuraDock.Desktop.Common.Controls;

// The faded text of an empty field. The style of the fields draws it.
public static class Placeholder
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.RegisterAttached("Text", typeof(string), typeof(Placeholder), new PropertyMetadata(""));

    public static string GetText(DependencyObject field) => (string)field.GetValue(TextProperty);

    public static void SetText(DependencyObject field, string text) => field.SetValue(TextProperty, text);

    internal static TextBox WithPlaceholder(this TextBox field, string text)
    {
        SetText(field, text);
        return field;
    }
}
