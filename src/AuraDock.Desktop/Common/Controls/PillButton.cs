using System.Windows;
using System.Windows.Controls;

namespace AuraDock.Desktop.Common.Controls;

internal static class PillButton
{
    public static Button Create(string text, Action execute, bool isSelected = false)
    {
        var button = new Button
        {
            Content = text,
            Style = (Style)Application.Current.FindResource(isSelected ? "SelectedPill" : "Pill"),
            Margin = new Thickness(0, 0, 6, 6)
        };
        button.Click += (_, _) => execute();
        return button;
    }
}
