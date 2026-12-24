using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.DesktopArea.Widgets;

internal sealed class WidgetHost : Border
{
    public const double ContentPadding = 14;
    private const double DragThreshold = 5;

    private readonly PopupSurface surface;
    private Point? pressedAt;
    private Point origin;

    public WidgetHost(FrameworkElement content, ShellTheme theme, double width)
    {
        Content = content;
        surface = new PopupSurface(content, theme, ContentPadding) { Width = width };
        Child = surface;
        TextElement.SetForeground(this, new PopupBrushes(theme).Text);
        TextElement.SetFontSize(this, 14);
        MouseLeftButtonDown += OnPressed;
        MouseMove += OnMoved;
        MouseLeftButtonUp += (_, _) => Finish();
        LostMouseCapture += (_, _) => Finish();
        SizeChanged += (_, _) => BoundsChanged?.Invoke();
    }

    public event Action? BoundsChanged;
    public event Action<Point>? Dropped;

    public FrameworkElement Content { get; }

    public Rect Bounds => new(Canvas.GetLeft(this) + PopupSurface.ShadowRoom, Canvas.GetTop(this) + PopupSurface.ShadowRoom, surface.ActualWidth, surface.ActualHeight);

    public void MoveTo(double left, double top)
    {
        Canvas.SetLeft(this, left - PopupSurface.ShadowRoom);
        Canvas.SetTop(this, top - PopupSurface.ShadowRoom);
    }

    public void SetGlass(Brush? brush) => surface.SetGlass(brush);

    private void OnPressed(object sender, MouseButtonEventArgs arguments)
    {
        pressedAt = arguments.GetPosition((IInputElement)Parent);
        origin = Bounds.TopLeft;
        arguments.Handled = true;
    }

    // The mouse is captured only when a drag begins, so the buttons inside still receive their clicks.
    private void OnMoved(object sender, MouseEventArgs arguments)
    {
        if (pressedAt is not { } start) return;
        if (arguments.LeftButton != MouseButtonState.Pressed)
        {
            pressedAt = null;
            return;
        }
        var distance = arguments.GetPosition((IInputElement)Parent) - start;
        if (!IsMouseCaptured && (distance.Length < DragThreshold || !CaptureMouse())) return;
        MoveTo(origin.X + distance.X, origin.Y + distance.Y);
    }

    private void Finish()
    {
        if (pressedAt is null) return;
        pressedAt = null;
        if (!IsMouseCaptured && Bounds.TopLeft == origin) return;
        ReleaseMouseCapture();
        Dropped?.Invoke(Bounds.TopLeft);
    }
}
