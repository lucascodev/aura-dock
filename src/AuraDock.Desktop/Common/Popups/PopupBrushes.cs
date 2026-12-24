using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Popups;

internal sealed class PopupBrushes(ShellTheme theme)
{
    public Brush Accent { get; } = ThemeColors.ToBrush(theme.Appearance.AccentColor);
    public Brush Fill { get; } = ThemeColors.ToBrush(theme.Menu.TextColor, 0.12);
    public Brush FillHover { get; } = ThemeColors.ToBrush(theme.Menu.TextColor, 0.22);
    public Brush Divider { get; } = ThemeColors.ToBrush(theme.Menu.TextColor, 0.2);
    public Brush Text { get; } = ThemeColors.ToBrush(theme.Menu.TextColor);
}
