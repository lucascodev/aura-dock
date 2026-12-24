using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;

namespace AuraDock.Desktop.Features.Terminal.Tabs;

internal sealed class TerminalTab : Grid
{
    private const double TopSpace = 8;
    private const double IdleOpacity = 0.7;
    private const double DragDistance = 6;

    private readonly TabShape shape = new();
    private readonly Border hover = new() { CornerRadius = new CornerRadius(8), Margin = new Thickness(4, 2, 4, 5), Visibility = Visibility.Collapsed };
    private readonly Border separator = new() { Width = 1, Height = 18, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock title = new() { FontSize = 13, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock folder = new() { FontSize = 12, Opacity = 0.6, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 1, 0, 0) };
    private readonly Border closeButton;
    private readonly DockPanel content = new() { Margin = new Thickness(12, 0, 8, 0) };
    private bool isSelected;
    private double? pressedAt;

    public TerminalTab(TerminalPane pane, Action select, Action close)
    {
        Pane = pane;
        Margin = new Thickness(0, TopSpace, 0, 0);
        Background = Brushes.Transparent;
        shape.SetResourceReference(TabShape.FillProperty, "TerminalBack");
        hover.SetResourceReference(Border.BackgroundProperty, "SidebarFill");
        separator.SetResourceReference(Border.BackgroundProperty, "Divider");
        closeButton = CreateCloseButton(close);

        var badge = ShellBadge.Create(pane.Profile);
        badge.Margin = new Thickness(0, 0, 8, 0);
        DockPanel.SetDock(badge, System.Windows.Controls.Dock.Left);
        DockPanel.SetDock(closeButton, System.Windows.Controls.Dock.Right);
        DockPanel.SetDock(title, System.Windows.Controls.Dock.Left);
        foreach (var element in new UIElement[] { badge, closeButton, title, folder }) content.Children.Add(element);
        foreach (var element in new UIElement[] { separator, hover, shape, content }) Children.Add(element);

        MouseLeftButtonDown += (_, arguments) =>
        {
            arguments.Handled = true;
            select();
            pressedAt = arguments.GetPosition((IInputElement)Parent).X;
            CaptureMouse();
        };
        MouseMove += (_, arguments) => Drag(arguments);
        MouseLeftButtonUp += (_, _) => ReleaseMouseCapture();
        LostMouseCapture += (_, _) => pressedAt = null;
        MouseDown += (_, arguments) =>
        {
            if (arguments.ChangedButton == MouseButton.Middle) close();
        };
        MouseEnter += (_, _) => UpdateLook();
        MouseLeave += (_, _) => UpdateLook();
        pane.TitleChanged += UpdateTitle;
        UpdateTitle();
        UpdateLook();
    }

    // The position of the mouse inside the strip, while the tab is being dragged.
    public event Action<double>? Dragged;

    public TerminalPane Pane { get; }

    // The line on the side is only useful between two tabs that are both closed.
    public void SetState(bool selected, bool showsSeparator)
    {
        isSelected = selected;
        SetZIndex(this, selected ? 1 : 0);
        separator.Visibility = showsSeparator ? Visibility.Visible : Visibility.Hidden;
        UpdateLook();
    }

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
        shape.Visibility = isSelected ? Visibility.Visible : Visibility.Collapsed;
        hover.Visibility = !isSelected && IsMouseOver ? Visibility.Visible : Visibility.Collapsed;
        content.Opacity = isSelected || IsMouseOver ? 1 : IdleOpacity;
        closeButton.Visibility = isSelected || IsMouseOver ? Visibility.Visible : Visibility.Hidden;
    }

    private void UpdateTitle()
    {
        title.Text = Pane.Title;
        folder.Text = Pane.IsBusy ? "" : Pane.FolderName;
        ToolTip = $"{Pane.Title}\n{Pane.Folder}";
    }

    private static Border CreateCloseButton(Action close)
    {
        var button = new Border
        {
            Width = 20,
            Height = 20,
            CornerRadius = new CornerRadius(6),
            Background = Brushes.Transparent,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(6, 0, 0, 0),
            ToolTip = T("Close tab (Ctrl+Shift+W)"),
            Child = new TextBlock { Text = "\uE711", FontFamily = GlyphText.Family, FontSize = 9, Opacity = 0.8, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
        };
        button.MouseEnter += (_, _) => button.SetResourceReference(Border.BackgroundProperty, "Fill");
        button.MouseLeave += (_, _) => button.Background = Brushes.Transparent;
        button.MouseLeftButtonDown += (_, arguments) => arguments.Handled = true;
        button.MouseLeftButtonUp += (_, arguments) =>
        {
            arguments.Handled = true;
            close();
        };
        return button;
    }
}
