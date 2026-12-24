using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;

namespace AuraDock.Desktop.Common.Tabs;

// What the tabs of our windows have in common: selecting, dragging, closing and the looks of each state.
internal abstract class TabHeader : Grid
{
    private const double IdleOpacity = 0.7;
    private const double DragDistance = 6;

    private readonly FrameworkElement selectedLook;
    private readonly Border hover = new() { CornerRadius = new CornerRadius(8), Margin = new Thickness(4, 2, 4, 5), Visibility = Visibility.Collapsed };
    private readonly Border separator = new() { Width = 1, Height = 18, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
    private readonly Border closeButton;
    private readonly DockPanel content = new() { Margin = new Thickness(12, 0, 8, 0) };
    private bool isSelected;
    private double? pressedAt;

    protected TabHeader(FrameworkElement selectedLook, string closeToolTip)
    {
        this.selectedLook = selectedLook;
        Background = Brushes.Transparent;
        hover.SetResourceReference(Border.BackgroundProperty, "SidebarFill");
        separator.SetResourceReference(Border.BackgroundProperty, "Divider");
        closeButton = CreateCloseButton(closeToolTip);
        DockPanel.SetDock(closeButton, System.Windows.Controls.Dock.Right);
        content.Children.Add(closeButton);
        foreach (var element in new UIElement[] { separator, hover, selectedLook, content }) Children.Add(element);

        MouseLeftButtonDown += (_, arguments) =>
        {
            arguments.Handled = true;
            Pressed?.Invoke();
            pressedAt = arguments.GetPosition((IInputElement)Parent).X;
            CaptureMouse();
        };
        MouseMove += (_, arguments) => Drag(arguments);
        MouseLeftButtonUp += (_, _) => ReleaseMouseCapture();
        LostMouseCapture += (_, _) => pressedAt = null;
        MouseDown += (_, arguments) =>
        {
            if (arguments.ChangedButton == MouseButton.Middle) CloseRequested?.Invoke();
        };
        MouseEnter += (_, _) => UpdateLook();
        MouseLeave += (_, _) => UpdateLook();
        UpdateLook();
    }

    public event Action? Pressed;
    public event Action? CloseRequested;

    // The position of the mouse inside the strip, while the tab is being dragged.
    public event Action<double>? Dragged;

    // The line on the side is only useful between two tabs that are both closed.
    public void SetState(bool selected, bool showsSeparator)
    {
        isSelected = selected;
        SetZIndex(this, selected ? 1 : 0);
        separator.Visibility = showsSeparator ? Visibility.Visible : Visibility.Hidden;
        UpdateLook();
    }

    // From left to right. The last one takes the room that is left.
    protected void SetContent(params UIElement[] elements)
    {
        foreach (var element in elements)
        {
            DockPanel.SetDock(element, System.Windows.Controls.Dock.Left);
            content.Children.Add(element);
        }
    }

    protected void Press() => Pressed?.Invoke();

    private void Drag(MouseEventArgs arguments)
    {
        if (pressedAt is not { } start || !IsMouseCaptured) return;
        var position = arguments.GetPosition((IInputElement)Parent).X;
        if (Math.Abs(position - start) < DragDistance) return;
        pressedAt = double.NegativeInfinity;
        Dragged?.Invoke(position);
    }

    private void UpdateLook()
    {
        selectedLook.Visibility = isSelected ? Visibility.Visible : Visibility.Collapsed;
        hover.Visibility = !isSelected && IsMouseOver ? Visibility.Visible : Visibility.Collapsed;
        content.Opacity = isSelected || IsMouseOver ? 1 : IdleOpacity;
        closeButton.Visibility = isSelected || IsMouseOver ? Visibility.Visible : Visibility.Hidden;
    }

    private Border CreateCloseButton(string toolTip)
    {
        var button = new Border
        {
            Width = 20,
            Height = 20,
            CornerRadius = new CornerRadius(6),
            Background = Brushes.Transparent,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(6, 0, 0, 0),
            ToolTip = toolTip,
            Child = new TextBlock { Text = "\uE711", FontFamily = GlyphText.Family, FontSize = 9, Opacity = 0.8, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
        };
        button.MouseEnter += (_, _) => button.SetResourceReference(Border.BackgroundProperty, "Fill");
        button.MouseLeave += (_, _) => button.Background = Brushes.Transparent;
        button.MouseLeftButtonDown += (_, arguments) => arguments.Handled = true;
        button.MouseLeftButtonUp += (_, arguments) =>
        {
            arguments.Handled = true;
            CloseRequested?.Invoke();
        };
        return button;
    }
}
