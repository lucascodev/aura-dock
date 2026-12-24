using System.Windows;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Popups;

internal sealed class PopupHost(GlassRenderer glass)
{
    private readonly PressDismissal dismissal = new();
    private PopupKind? dismissed;
    private PopupWindow? current;

    public void Toggle(PopupKind kind, Func<FrameworkElement> createContent, ShellTheme theme, Func<Size, Point> place, bool opensUpward = false)
    {
        var isSameKind = current?.Kind == kind || (dismissal.Consume() && dismissed == kind);
        Close();
        if (isSameKind) return;

        var popup = new PopupWindow(kind, createContent(), theme, glass);
        popup.Deactivated += (_, _) => Remember(kind);
        popup.Closed += (_, _) =>
        {
            if (current == popup) current = null;
        };
        current = popup;
        popup.ShowAt(place, opensUpward);
    }

    // The dock and the bar are raised after a panel opens, and the keyboard must stay with the panel.
    public void Focus() => current?.Activate();

    private void Remember(PopupKind kind)
    {
        dismissed = kind;
        dismissal.Record();
    }

    public void Close()
    {
        current?.CloseOnce();
        current = null;
    }
}
