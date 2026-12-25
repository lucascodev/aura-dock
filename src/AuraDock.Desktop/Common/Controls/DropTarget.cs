using System.Windows;

namespace AuraDock.Desktop.Common.Controls;

// Windows does not report the mouse over a control during a drag. The style of the rows draws the highlight.
public static class DropTarget
{
    public static readonly DependencyProperty IsActiveProperty = DependencyProperty.RegisterAttached("IsActive", typeof(bool), typeof(DropTarget), new PropertyMetadata(false));

    public static bool GetIsActive(DependencyObject control) => (bool)control.GetValue(IsActiveProperty);

    public static void SetIsActive(DependencyObject control, bool value) => control.SetValue(IsActiveProperty, value);
}
