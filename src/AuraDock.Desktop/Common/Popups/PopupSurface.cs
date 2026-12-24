using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Popups;

internal sealed class PopupSurface : Grid
{
    public const double ShadowRoom = 20;

    private readonly Border glass;

    public PopupSurface(UIElement content, ShellTheme theme, double padding, double? cornerRadius = null)
    {
        var appearance = theme.Appearance;
        var corners = new CornerRadius(cornerRadius ?? theme.Menu.CornerRadius);
        Margin = new Thickness(ShadowRoom);
        glass = new Border
        {
            CornerRadius = corners,
            Background = ThemeColors.ToBrush(theme.Menu.BackgroundColor),
            Effect = appearance.ShadowOpacity > 0
                ? new DropShadowEffect { BlurRadius = 18, ShadowDepth = 3, Direction = 270, Opacity = appearance.ShadowOpacity }
                : null
        };
        Children.Add(glass);
        Children.Add(new Border
        {
            Child = content,
            Padding = new Thickness(padding),
            CornerRadius = corners,
            Background = ThemeColors.ToBrush(theme.Menu.BackgroundColor, theme.Menu.BackgroundOpacity),
            BorderBrush = ThemeColors.ToBrush(appearance.BorderColor, appearance.BorderOpacity),
            BorderThickness = new Thickness(appearance.BorderThickness)
        });
    }

    public void SetGlass(Brush? brush)
    {
        if (brush is not null) glass.Background = brush;
    }
}
