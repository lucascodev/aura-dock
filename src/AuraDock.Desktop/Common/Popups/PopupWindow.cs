using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Common.Animations;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Popups;

internal sealed class PopupWindow : Window
{
    private readonly FrameworkElement content;
    private readonly ShellTheme theme;
    private readonly GlassRenderer glass;
    private bool isClosing;

    public PopupWindow(PopupKind kind, FrameworkElement content, ShellTheme theme, GlassRenderer glass)
    {
        Kind = kind;
        this.content = content;
        this.theme = theme;
        this.glass = glass;

        Title = "Aura Dock";
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        ShowInTaskbar = false;
        Topmost = true;
        SizeToContent = SizeToContent.WidthAndHeight;
        WindowStartupLocation = WindowStartupLocation.Manual;
        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        FontSize = 14;
        Foreground = ThemeColors.ToBrush(theme.Menu.TextColor);
        Content = content;
        var brushes = new PopupBrushes(theme);
        Resources["Ink"] = brushes.Text;
        Resources["Fill"] = brushes.Fill;
        Resources["Divider"] = brushes.Divider;
        Resources["Accent"] = brushes.Accent;

        Deactivated += (_, _) => CloseOnce();
        Closing += (_, _) => isClosing = true;
        PreviewKeyDown += OnKeyDown;
    }

    public PopupKind Kind { get; }

    public void ShowAt(Func<Size, Point> place, bool opensUpward)
    {
        content.Measure(new Size(PrimaryScreen.Width, PrimaryScreen.Height));
        var position = place(content.DesiredSize);
        MoveTo(position);
        Show();
        UpdateLayout();
        PaintGlassOnResize();
        // What arrives after it opens makes it taller, and it must grow away from the dock.
        SizeChanged += (_, _) => MoveTo(place(new Size(ActualWidth, ActualHeight)));
        Activate();
        PopupAnimator.Play(content, theme.Menu, opensUpward);
    }

    private void MoveTo(Point position)
    {
        if (Left == position.X && Top == position.Y) return;
        Left = position.X;
        Top = position.Y;
        foreach (var surface in GetSurfaces()) PaintGlass(surface);
    }

    public void CloseOnce()
    {
        if (isClosing) return;
        isClosing = true;
        Close();
    }

    private void PaintGlassOnResize()
    {
        foreach (var surface in GetSurfaces())
        {
            PaintGlass(surface);
            surface.SizeChanged += (_, _) => PaintGlass(surface);
        }
    }

    private void PaintGlass(PopupSurface surface)
    {
        if (surface.ActualWidth <= 0 || surface.ActualHeight <= 0) return;
        var origin = surface.TranslatePoint(new Point(), this);
        surface.SetGlass(glass.CreateBrush(new Rect(Left + origin.X, Top + origin.Y, surface.ActualWidth, surface.ActualHeight), theme.Dock.Blur));
    }

    private IEnumerable<PopupSurface> GetSurfaces() => FindSurfaces(content);

    // A panel may be made of many pieces of glass, inside other containers.
    private static IEnumerable<PopupSurface> FindSurfaces(UIElement element) => element switch
    {
        PopupSurface surface => [surface],
        Panel panel => panel.Children.Cast<UIElement>().SelectMany(FindSurfaces),
        _ => []
    };

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        if (arguments.Key != Key.Escape) return;
        arguments.Handled = true;
        CloseOnce();
    }
}
